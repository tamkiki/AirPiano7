using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DesertBloom
{
    public sealed partial class BloomApp : MonoBehaviour
    {
        public sealed class FallingPetal { public int Note; public Vector2 Start; public float Progress,Life=1,Phase; public bool Landed; public double StartedAt; }
        public readonly List<FallingPetal> Falling=new List<FallingPetal>(7);
        public readonly float[] Glow=new float[7],Open=new float[7];
        public readonly float[][] Attached=new float[7][], Regrow=new float[7][];
        readonly int[] nextPetal=new int[7];
        readonly KeyCode[] letters={KeyCode.A,KeyCode.S,KeyCode.D,KeyCode.F,KeyCode.G,KeyCode.H,KeyCode.J};
        public BloomAudio Audio {get;private set;}
        public ArduinoInput Serial {get;private set;}
        public BloomChallenge Challenge {get;private set;}
        public int SelectedSongIndex {get;private set;}
        public BloomSong SelectedSong => BloomSongs.All[SelectedSongIndex];
        public float Clock {get;private set;}
        public int Scale {get;private set;}
        public int GuideStep {get;private set;}
        public int TriggerCount {get;private set;}
        public bool Preset528 => false;
        public bool Harmony {get=>false;set{}} // Compatibility: accompaniment is permanently disabled.
        public bool Guide=true;
        public BloomInstrument Instrument {get;private set;}
        public bool Mixed {get;private set;}
        public Vector4 MixLevels {get;private set;}=new Vector4(.65f,.45f,.55f,0);
        public void SetInstrument(BloomInstrument instrument) {
            Instrument=(BloomInstrument)Mathf.Clamp((int)instrument,0,2);
            Mixed=false;RefreshPendingSound();
        }
        public void SetMixEnabled(bool enabled){Mixed=enabled;RefreshPendingSound();}
        public void SetMixLevel(int index,float value){var levels=MixLevels;levels[Mathf.Clamp(index,0,2)]=Mathf.Clamp01(value);MixLevels=levels;Mixed=true;RefreshPendingSound();}
        public void SetReverb(float value){Reverb=Mathf.Clamp01(value);if(Audio!=null)Audio.SetReverb(Reverb);RefreshPendingSound();}
        public void UseOriginalSound(){SetMixEnabled(false);SetHarmony(false);SetReverb(0);}
        void RefreshPendingSound(){foreach(var note in pending)if(!note.Scheduled && (note.Source==NoteSource.Demo || note.Source==NoteSource.Preview)){var settings=note.Settings;settings.Instrument=Instrument;settings.Mixed=Mixed;settings.MixLevels=MixLevels;settings.Reverb=Reverb;note.Settings=settings;}if(Mixed && MixLevels.x+MixLevels.y+MixLevels.z<=.001f)Audio.StopHarmony();}
        public bool Replay {get;private set;}
        public bool Demo {get;private set;}
        public bool TakeReplay => Replay && !Demo;
        public BloomFeedback Feedback {get;}=new BloomFeedback();
        public int RecordedCount => recording.Count;
        public int PendingCount => pending.Count;
        int feedbackPitch,lastSoundedPitch,lastSoundedKey=-1;
        public void SetHarmony(bool unused) {if(Audio!=null)Audio.StopHarmony();}
        public event System.Action<SoundedNote> NoteSounded;
        public enum NoteSource { Live, Demo, Take, Preview, Warmup }
        public struct SoundSettings {
            public BloomInstrument Instrument;
            public bool Mixed;
            public Vector4 MixLevels;
            public int MelodyPitch;
            public bool CustomPitch;
            public bool MelodyLine;
            public int Scale;
            public bool Tuning,Harmony;
            public float Reverb;
            public int HarmonyRoot,SongIndex;
            public bool ArrangedChord;
            public int ChordBass;
            public bool HarmonyAttack,RewardFlower;
            public float NoteSeconds;
        }
        public struct SoundedNote {
            public int Note;
            public SoundSettings Settings;
            public NoteSource Source;
            public double DspTime;
        }
        public struct RecordedNote {
            public int Note;
            public double Offset;
            public SoundSettings Settings;
        }
        sealed class PendingNote {
            public int Note,GuideIndex;
            public SoundSettings Settings;
            public NoteSource Source;
            public double Start,Due;
            public bool Started,Scheduled;
        }
        readonly List<RecordedNote> recording=new List<RecordedNote>();
        readonly List<PendingNote> pending=new List<PendingNote>();
        double takeOrigin,playbackEnd;
        bool newTakeOnInput;
        public IReadOnlyList<RecordedNote> RecordedNotes => recording;
        public float Reverb=0;
        string readout="";
        public string Readout => readout;
        public BloomUI UI {get;private set;}
        public BloomViewport Viewport {get;private set;}
        public DinoOrchardView Dino {get;private set;}
        public BloomTheme Theme {get;private set;}
        [HideInInspector] public BloomTheme StartingTheme=BloomTheme.Flowers;
        [HideInInspector] public AirPianoSceneLayout SceneLayout;
        public AirPianoSceneNavigation SceneNavigation {get;private set;}
        public bool DinoTheme=>Theme==BloomTheme.Dino;
        public void SetTheme(BloomTheme theme) {
            if(Theme==theme)return;
            Theme=theme;
            if(Dino!=null)Dino.RefreshTheme();
            if(SceneNavigation!=null)SceneNavigation.Request(theme);
        }
        public Vector2 FlowerPosition(int i) => new Vector2(BloomData.KeyX(i),720*BloomData.Y[i]+Mathf.Sin(Clock*.9f+i*.85f)*7);
        void Awake() {
            DontDestroyOnLoad(transform.root.gameObject);
            Theme=StartingTheme;
            if(SceneLayout==null)throw new System.InvalidOperationException("Open an authored AirPiano scene");
            SceneNavigation=SceneLayout.SceneManager;
            Application.targetFrameRate=60;
            BloomCatalog.Initialize();
            SelectedSongIndex=System.Array.FindIndex(BloomSongs.All,s=>s.Id=="happy-birthday");
            if(SelectedSongIndex<0)SelectedSongIndex=0;
            for(int i=0;i<7;i++){Open[i]=.45f;Attached[i]=new float[BloomData.Petals[i]];Regrow[i]=new float[BloomData.Petals[i]];for(int j=0;j<Attached[i].Length;j++)Attached[i][j]=1;}
            Audio=SceneLayout.AudioManager; Audio.Initialize();UseOriginalSound();
            Serial=SceneLayout.ArduinoManager; Serial.Note=i=>TriggerNote(i,true);
            Challenge=SceneLayout.GameModeManager;Challenge.Initialize(this);
            Serial.Zone=Challenge.UpdateZone;
            UseSongScale();
            QualitySettings.antiAliasing=8;
            Viewport=SceneLayout.MainCamera.GetComponent<BloomViewport>();Viewport.Refresh();
            var stage=SceneLayout.Viewport.gameObject;
            SceneLayout.Flowers=EnsureView(SceneLayout.Flowers,"Desert Flowers");SceneLayout.Flowers.App=this;
            Dino=EnsureView(SceneLayout.Dino,"Dino Orchard");SceneLayout.Dino=Dino;Dino.Initialize(this);
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomDino"))SetTheme(BloomTheme.Dino);
            UI=stage.GetComponent<BloomUI>();if(UI==null)UI=stage.AddComponent<BloomUI>();UI.Initialize(this);
            // Development-only verification sources may be present locally, but are not a game dependency.
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomVerify")){
                var verification=typeof(BloomApp).Assembly.GetType("DesertBloom.BloomRuntimeVerify");
                if(verification!=null)gameObject.AddComponent(verification);
            }
        }
        T EnsureView<T>(T existing,string title) where T:Graphic {
            if(existing!=null){
                if(existing.GetComponent<CanvasRenderer>()==null)existing.gameObject.AddComponent<CanvasRenderer>();
                existing.SetAllDirty();return existing;
            }
            var obj=new GameObject(title,typeof(RectTransform),typeof(CanvasRenderer));obj.transform.SetParent(SceneLayout.SceneObjects,false);
            var rect=(RectTransform)obj.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            return obj.AddComponent<T>();
        }
        SoundSettings CaptureSettings(int step) {
            step=Mathf.Clamp(step,0,SelectedSong.Notes.Length-1);
            bool custom=SelectedSong.Semitones!=null && (Guide || Challenge.Active || Demo);
            var settings=new SoundSettings{Instrument=Instrument,Mixed=Mixed,MixLevels=MixLevels,MelodyLine=Guide || Challenge.Active || Demo,Scale=Scale,Tuning=Preset528,Harmony=Harmony,Reverb=Reverb,CustomPitch=custom,MelodyPitch=custom?SelectedSong.Semitones[step]:BloomData.Intervals[Scale][SelectedSong.Notes[step]],
                SongIndex=SelectedSongIndex,HarmonyRoot=BloomHarmony.Root(SelectedSongIndex,step),HarmonyAttack=BloomHarmony.Attack(SelectedSongIndex,step),RewardFlower=true,
                NoteSeconds=(float)Mathf.Clamp((float)(Challenge.Chart.BeatSeconds*(Guide || Challenge.Active || Demo?1:Challenge.Speed)*System.Math.Min(SelectedSong.Beats[step]*.82,SelectedSong.Gates==null?SelectedSong.Beats[step]:SelectedSong.Gates[step])*.88),.25f,3.8f)};
            if(custom && BloomArrangement.Chord(SelectedSong,step,out int bass,out bool attack)){settings.ArrangedChord=true;settings.ChordBass=bass;settings.HarmonyAttack=attack;}
            return settings;
        }
        public void ReceiveJudgment(BloomJudgment judgment,int actual,int expected,double now){
            if(judgment!=BloomJudgment.None && judgment!=BloomJudgment.Ready && judgment!=BloomJudgment.Travel){int step=Mathf.Clamp(Challenge.Engine.Index,0,SelectedSong.Notes.Length-1);feedbackPitch=SelectedSong.Pitch(actual>=0?actual:expected,step);}
            Feedback.Apply(judgment,actual,expected,now);
        }
        public void TriggerNote(int note,bool fromArduino=false) {
            if(fromArduino && UI!=null && UI.KeyboardCaptured)return;
            if(note<0 || note>6 || !SelectedSong.Available)return;
            double now=AudioSettings.dspTime;
            if(UI!=null)UI.PulseKey(note);
            bool inChallenge=Challenge!=null && Challenge.Active;
            int step=inChallenge?Challenge.Engine.Index:GuideStep;
            int expected=inChallenge?Challenge.Engine.Expected:SelectedSong.Notes[GuideStep];
            var settings=CaptureSettings(step);
            settings.MelodyPitch=settings.CustomPitch?SelectedSong.Pitch(note,step):BloomData.Intervals[Scale][note];
            if(Challenge!=null && !Challenge.Submit(note,now,fromArduino)){
                // Preparation and early/travel inputs stay audible in both scenes without scoring.
                if(Challenge.Active && (Challenge.Engine.State==BloomRunState.Countdown || Challenge.Engine.Judgment==BloomJudgment.Travel && (!fromArduino || note==expected))){
                    settings.RewardFlower=false;settings.Harmony=false;settings.HarmonyAttack=false;
                    QueueNote(note,settings,now,NoteSource.Warmup);
                }
                return;
            }
            {
                if(Replay)StopPlayback(false);
                bool correct=!inChallenge && !Guide || note==expected;
                if(!inChallenge && !Guide){settings.HarmonyAttack=true;settings.HarmonyRoot=BloomHarmony.FreeRoot(note);}
                settings.RewardFlower=correct;
                if(!correct){settings.HarmonyAttack=false;}
                if(!inChallenge && Guide){feedbackPitch=settings.MelodyPitch;Feedback.Apply(correct?BloomJudgment.Perfect:BloomJudgment.Wrong,note,expected,now);}
                else if(!inChallenge)Feedback.Played(note,now);
                if(newTakeOnInput){recording.Clear();newTakeOnInput=false;}
                if(recording.Count==0)takeOrigin=now;
                recording.Add(new RecordedNote{Note=note,Offset=now-takeOrigin,Settings=settings});
                if(Guide && note==SelectedSong.Notes[GuideStep])GuideStep=(GuideStep+1)%SelectedSong.Notes.Length;
            }
            QueueNote(note,settings,now,NoteSource.Live);
        }
        void QueueNote(int note,SoundSettings settings,double start,NoteSource source,int guideIndex=-1) {
            settings.Harmony=false;settings.HarmonyAttack=false; // Also sanitize older recorded takes.
            TriggerCount++;
            var pendingNote=new PendingNote{Note=note,Settings=settings,Start=start,Due=start+.015,Source=source,GuideIndex=guideIndex};
            pending.Add(pendingNote);
            if(start<=AudioSettings.dspTime){pendingNote.Started=true;StartVisual(pendingNote);pendingNote.Scheduled=true;ScheduleSound(pendingNote);}
        }
        void ApplyRecordedSettings(SoundSettings settings) {
            Instrument=settings.Instrument;
            Mixed=settings.Mixed;MixLevels=settings.MixLevels;
            Scale=settings.Scale;Harmony=settings.Harmony;
            Reverb=settings.Reverb;Audio.SetReverb(Reverb);
        }
        void StartVisual(PendingNote note) {
            int index=note.Note;
            if(note.Source==NoteSource.Take)ApplyRecordedSettings(note.Settings);
            if(note.Source==NoteSource.Demo)GuideStep=note.GuideIndex>=0?note.GuideIndex:GuideStep;
            if(!note.Settings.RewardFlower)return;
            Glow[index]=1;Open[index]=Mathf.Min(1.2f,Open[index]+.45f);
        }
        void ScheduleSound(PendingNote note) {
            int index=note.Note;var settings=note.Settings;
            int semi=settings.MelodyPitch;
            float sum=settings.Mixed?settings.MixLevels.x+settings.MixLevels.y+settings.MixLevels.z:1;
            double at=note.Due;
            Audio.BeginMelodyNote(semi,at,settings.MelodyLine);
            for(int i=0;i<3;i++) {
                float weight=settings.Mixed?(sum>.001f?settings.MixLevels[i]/sum:0):(i==(int)settings.Instrument?1:0);
                if(weight<=0)continue;
                note.Due=System.Math.Max(note.Due,Audio.ToneAt(semi,settings.Tuning,at,.88f*weight,(index/6f-.5f)*.65f,settings.NoteSeconds,false,(BloomInstrument)i));
            }
        }
        void LandNote(PendingNote note) {
            int index=note.Note;var settings=note.Settings;
            lastSoundedKey=index;lastSoundedPitch=settings.MelodyPitch;
            if(settings.RewardFlower){Glow[index]=1;Open[index]=1.12f;}
            if(note.Source==NoteSource.Demo || note.Source==NoteSource.Take){Feedback.Played(index,AudioSettings.dspTime);if(UI!=null)UI.PulseKey(index);}
            readout=BloomData.PitchName(settings.MelodyPitch)+" / "+(settings.Mixed?"Instrument mix":BloomInstruments.Names[(int)settings.Instrument])+" / "+BloomData.Frequency(settings.MelodyPitch).ToString("F1")+" Hz";
            NoteSounded?.Invoke(new SoundedNote{Note=index,Settings=settings,Source=note.Source,DspTime=note.Due});
        }
        public void SetScale(int index) {
            if(Challenge!=null && Challenge.Active)Challenge.Cancel();
            Scale=Mathf.Clamp(index,0,BloomData.Intervals.Length-1);
            Guide=false;
            if(Replay)StopPlayback();
            readout=BloomData.ScaleNames[Scale];
        }
        // Compatibility for old verification callers; there is one fixed tuning now.
        public void SetTuning(bool unused) { }
        public void SetGuide(bool enabled){if(Challenge.Active)Challenge.Cancel();if(Replay)StopPlayback();Guide=enabled;if(enabled)UseSongScale();}
        public void UseSongScale(){Scale=BloomSongs.MajorScale;}
        public void SelectSong(int index) {
            Challenge.Cancel();StopPlayback();SelectedSongIndex=Mathf.Clamp(index,0,BloomSongs.All.Length-1);GuideStep=0;Guide=true;
            UseSongScale();Challenge.RebuildChart();newTakeOnInput=true;
            readout="Level "+SelectedSong.Level+" / "+SelectedSong.Title;
        }
        public bool KeyUsed(int note)=>TakeReplay || SelectedSong.Semitones==null || !(Guide || Challenge.Active || Demo) || System.Array.IndexOf(SelectedSong.Notes,note)>=0;
        public string KeyLabel(int note){
            if(TakeReplay && note==lastSoundedKey)return BloomData.PitchName(lastSoundedPitch);
            if(SelectedSong.Semitones==null || !(Guide || Challenge.Active || Demo))return BloomData.Notes[Scale][note];
            if(Feedback.FeedbackActive(AudioSettings.dspTime) && note==(Feedback.Judgment==BloomJudgment.Miss?Feedback.Expected:Feedback.Actual))return BloomData.PitchName(feedbackPitch);
            if(Replay && note==lastSoundedKey)return BloomData.PitchName(lastSoundedPitch);
            int step=Challenge.Active?Challenge.Engine.Index:GuideStep;return BloomData.PitchName(SelectedSong.Pitch(note,step));
        }
        public void StartDemo() {
            if(!SelectedSong.Available)return;
            Challenge.Cancel();UseSongScale();Challenge.RebuildChart();
            StopPlayback();Replay=Demo=true;Guide=true;GuideStep=0;newTakeOnInput=true;
            playbackEnd=QueueSongPass(NoteSource.Demo,AudioSettings.dspTime+.12);
            readout=SelectedSong.Title+" / song demo";
        }
        public void AuditionSound() {
            Challenge.Cancel();StopPlayback();double origin=AudioSettings.dspTime+.08;
            int[] pitches={0,4,7,12};
            for(int i=0;i<pitches.Length;i++)QueueNote(i,new SoundSettings{Instrument=Instrument,Mixed=Mixed,MixLevels=MixLevels,MelodyPitch=pitches[i],CustomPitch=true,MelodyLine=true,Reverb=Reverb,NoteSeconds=1.8f,RewardFlower=false},origin+i*.48,NoteSource.Preview);
            readout="Sound preview / "+(Mixed?"instrument mix":BloomInstruments.Names[(int)Instrument]);
        }
        double QueueSongPass(NoteSource source,double origin) {
            var chart=Challenge.Chart;
            for(int i=0;i<SelectedSong.Notes.Length;i++) {
                QueueNote(SelectedSong.Notes[i],CaptureSettings(i),origin+chart.Onsets[i],source,i);
            }
            return origin+chart.Duration+.1;
        }
        public bool StartReplay() {
            if(recording.Count==0){readout="Play some notes first, then replay your performance.";return false;}
            Challenge.Cancel();
            StopPlayback();Replay=true;Demo=false;newTakeOnInput=true;
            double origin=AudioSettings.dspTime+.12;
            foreach(var note in recording)QueueNote(note.Note,note.Settings,origin+note.Offset,NoteSource.Take);
            playbackEnd=0;foreach(var note in pending)playbackEnd=System.Math.Max(playbackEnd,note.Due+.4);
            readout="Replaying your performance / "+recording.Count+" notes";
            return true;
        }
        public void StopPlayback(bool resetDemoGuide=true) {
            bool wasDemo=Demo;
            if(Dino!=null)Dino.ResetScene();
            Replay=Demo=false;pending.Clear();Falling.Clear();Audio.Silence();Feedback.Clear();
            if(wasDemo && resetDemoGuide){GuideStep=0;readout="Demo stopped";}
        }
        public void NewTake() {
            ResetPerformance();recording.Clear();newTakeOnInput=false;
            readout="New performance / recording your next notes.";
        }
        public void ResetPerformance() {
            if(Challenge!=null)Challenge.Cancel();
            StopPlayback();GuideStep=0;
            for(int i=0;i<7;i++){Glow[i]=0;Open[i]=.45f;for(int j=0;j<Attached[i].Length;j++){Attached[i][j]=1;Regrow[i][j]=0;}}
            readout="";
        }
        void Update() {
            float dt=Time.unscaledDeltaTime;Clock+=dt;
            if(UI!=null && Input.GetKeyDown(KeyCode.Escape))UI.DismissMenus();
            if(UI==null || !UI.KeyboardCaptured) {
                for(int i=0;i<7;i++)if(Input.GetKeyDown(letters[i]) || Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))TriggerNote(i);
                if(Input.GetKeyDown(KeyCode.Space)){if(TakeReplay)StopPlayback();else StartReplay();}
                if(Input.GetKeyDown(KeyCode.P)){if(Demo)StopPlayback();else StartDemo();}
                if(Input.GetKeyDown(KeyCode.R))ResetPerformance();
                if(Input.GetKeyDown(KeyCode.Return)){if(Challenge.Active)Challenge.EndRun();else Challenge.StartRun();}
            }
            for(int i=0;i<7;i++){Glow[i]=Mathf.MoveTowards(Glow[i],0,dt*.7f);Open[i]=Mathf.Lerp(Open[i],.42f,Mathf.Min(1,dt*.5f));for(int j=0;j<Attached[i].Length;j++){if(Regrow[i][j]>0)Regrow[i][j]-=dt;else Attached[i][j]=Mathf.Min(1,Attached[i][j]+dt*.72f);}}
            double now=AudioSettings.dspTime;
            for(int i=0;i<pending.Count;) {
                var note=pending[i];
                if(!note.Started && now>=note.Start){note.Started=true;StartVisual(note);}
                // Demonstrations know their future notes: leave room for a cold sample render.
                if(!note.Scheduled && now+(note.Source==NoteSource.Demo?.35:.1)>=note.Due){note.Scheduled=true;ScheduleSound(note);}
                if(now>=note.Due){LandNote(note);pending.RemoveAt(i);}else i++;
            }
            for(int i=Falling.Count-1;i>=0;i--) {
                var petal=Falling[i];petal.Progress=Mathf.Clamp01((float)((now-petal.StartedAt)/.85));
                if(petal.Progress>=1){petal.Landed=true;petal.Life-=dt*.54f;}
                if(petal.Life<=0)Falling.RemoveAt(i);
            }
            if(Replay && now>=playbackEnd && pending.Count==0){bool wasDemo=Demo;Replay=Demo=false;GuideStep=0;if(wasDemo)readout="Demo finished";}
        }
    }
}
