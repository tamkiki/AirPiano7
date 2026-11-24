using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
    public static class BloomCatalogVerify {
        static void Check(bool ok,string message){if(!ok){Application.Quit(2);throw new Exception("BLOOM_CATALOG_FAIL "+message);}Debug.Log("BLOOM_CATALOG_CHECK "+message);}
        static double Energy(float[] data,int pitch){double re=0,im=0,w=2*Math.PI*BloomData.Frequency(pitch)/AudioSettings.outputSampleRate;for(int i=0;i<data.Length;i++){double s=data[i]*(.5-.5*Math.Cos(2*Math.PI*i/(data.Length-1)));re+=s*Math.Cos(w*i);im+=s*Math.Sin(w*i);}return Math.Sqrt(re*re+im*im)/data.Length;}
        public static byte[] Fixture() {
            // C4 then running-status D4, tempo change, D#4: original test data, not a commercial song.
            byte[] track={0,255,81,3,7,161,32,0,144,60,90,129,112,62,90,129,112,128,60,0,129,112,62,0,0,255,81,3,15,66,64,129,112,144,63,90,131,96,128,63,0,0,255,47,0};
            var bytes=new List<byte>{77,84,104,100,0,0,0,6,0,0,0,1,1,224,77,84,114,107};int n=track.Length;bytes.AddRange(new[]{(byte)(n>>24),(byte)(n>>16),(byte)(n>>8),(byte)n});bytes.AddRange(track);return bytes.ToArray();
        }
        public static void Rules() {
            BloomCatalog.Initialize();Check(BloomSongs.All.Length>=18,"eighteen built-in songs and multiple genres");
            foreach(var pair in new[]{("happy-birthday",1),("jingle-bells",2),("ukko-nooa",4),("czardas",5)}) {
                var main=BloomSongs.All.First(s=>s.Id==pair.Item1);Check(main.Level==pair.Item2 && BloomCatalog.MainRank(main)==pair.Item2,"main playlist difficulty "+pair.Item1);
                var highlight=new BloomChart(main,new BloomAirProfile());
                Check(main.ScoreVersion=="highlights-v3" && highlight.Duration<45,"short highlight and independent score version "+main.Id);
                Debug.Log("BLOOM_HIGHLIGHT "+main.Id+" notes="+main.Notes.Length+" zones="+highlight.ZoneCount+" seconds="+highlight.Duration.ToString("F2"));
            }
            var manifest=JsonUtility.FromJson<BloomCatalog.Manifest>(Resources.Load<TextAsset>("Scores/catalog").text);
            Check(!manifest.songs.Any(s=>s.title=="Viva la Vida"),"Viva slot waits for the user's MIDI, without substitute music");
            Check(BloomSongs.All.First(s=>s.Id=="jingle-bells").Semitones.Take(8).SequenceEqual(new[]{4,4,4,4,4,4,4,7}),"Jingle Bells recognizable refrain");
            Check(BloomSongs.All.First(s=>s.Id=="sakkijarven-polkka").Semitones.Take(4).SequenceEqual(new[]{21,16,14,12}),"Finnish traditional A-strain pitches");
            var noah=BloomSongs.All.First(s=>s.Id=="ukko-nooa");
            Check(noah.Semitones.Take(8).SequenceEqual(new[]{4,4,4,4,7,5,2,2}) && noah.Notes.Length==25 && noah.Semitones.Distinct().Count()==5,"Ukko Nooa keeps the upper phrase and recognizable ending");
            Check(BloomCatalog.MainRank(BloomSongs.All.First(s=>s.Id=="sakkijarven-polkka"))==0,"polkka remains available outside the main five");
            Check(BloomSongs.All.First(s=>s.Id=="czardas").Semitones.Take(9).SequenceEqual(new[]{14,26,22,21,17,16,14,13,14}),"Csardas Allegro theme keeps octave leap and chromatic leading tone");
            bool hasViva=BloomSongs.All.Any(s=>BloomCatalog.MainRank(s)==3);
            foreach(var viva in BloomSongs.All.Where(s=>s.Source==BloomCatalog.VivaSource)){var chart=new BloomChart(viva,new BloomAirProfile());Check(chart.Duration<45 && chart.ZoneCount<=5,"Viva chorus is short and uses at most five gesture zones");Debug.Log("BLOOM_HIGHLIGHT viva notes="+viva.Notes.Length+" zones="+chart.ZoneCount+" seconds="+chart.Duration.ToString("F2"));}
            foreach(var local in BloomSongs.All.Where(s=>s.Source==BloomCatalog.VivaSource))Check(local.Notes.Length==29 && local.Semitones.Take(9).SequenceEqual(new[]{5,5,5,3,5,7,7,7,3}),"saved Viva import restores the chorus after note 38");
            foreach(int rank in new[]{1,2,4,5}){int index=Array.FindIndex(BloomSongs.All,s=>BloomCatalog.MainRank(s)==rank);int next=BloomCatalog.NextSong(index);Check(BloomCatalog.MainRank(BloomSongs.All[next])==(rank==1?2:rank==2?(hasViva?3:4):rank==4?5:1),"Next song stays on the playable main route "+rank);}
            Check(BloomSongs.All.Select(s=>s.Id).Distinct().Count()==BloomSongs.All.Length,"song IDs are unique");
            Check(BloomSongs.All.Count(s=>s.Category=="Piano")>=4 && BloomSongs.All.Count(s=>s.Category=="Violin")>=3,"piano and violin catalogs are populated");
            var elise=BloomSongs.All.First(s=>s.Id=="fur-elise");Check(elise.Semitones.Take(5).SequenceEqual(new[]{16,15,16,15,16}),"Fur Elise preserves E5 and D#5 in the source register");
            var spring=BloomSongs.All.First(s=>s.Id=="spring");Check(spring.Semitones.Take(7).SequenceEqual(new[]{16,20,20,20,18,16,23}),"Spring preserves the E-major violin theme");
            var fixture=BloomMidi.Parse(Fixture(),"Original MIDI test");
            Check(fixture.Semitones.SequenceEqual(new[]{0,2,3}),"MIDI running status and chromatic pitches parse");
            Check(Math.Abs(fixture.Beats[0]-.5)<.001 && Math.Abs(fixture.Beats[1]-2)<.001,"MIDI tempo changes preserve onset spacing");
            bool rejected=false;try{BloomMidi.Parse(new byte[14],"Invalid");}catch(InvalidDataException){rejected=true;}Check(rejected,"malformed MIDI is rejected");
        }
        public static IEnumerator Run(BloomApp app,string folder) {
            Rules();int original=BloomSongs.All.Length;
            app.UI.BrowseSongsButton.onClick.Invoke();yield return new WaitForSeconds(.15f);
            Check(app.UI.LibraryVisible,"browse button opens the song library");
            app.UI.CategoryButtons[7].onClick.Invoke();yield return new WaitForSeconds(.15f);
            Check(app.UI.LevelButtons.Count(b=>b.gameObject.activeInHierarchy)==4 && app.UI.PopMidiButton.gameObject.activeInHierarchy,"Main 5 shows four playable songs plus the Viva import slot");
            foreach(var entry in BloomSongs.All.Where(s=>BloomCatalog.MainRank(s)>0)) {
                int index=Array.IndexOf(BloomSongs.All,entry);var button=app.UI.LevelButtons[index];
                Check(Math.Abs(((RectTransform)button.transform).anchoredPosition.y+(BloomCatalog.MainRank(entry)-1)*54)<.1,"main slot order "+entry.Id);
                button.onClick.Invoke();Check(app.SelectedSong==entry,"main row selects "+entry.Id);app.UI.BrowseSongsButton.onClick.Invoke();
            }
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"catalog-main-five.png"));yield return new WaitForSeconds(.2f);
            app.UI.CategoryButtons[0].onClick.Invoke();yield return null;
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"catalog-all.png"));yield return new WaitForSeconds(.1f);
            foreach(int category in new[]{1,2,5}) {
                app.UI.CategoryButtons[category].onClick.Invoke();yield return new WaitForSeconds(.15f);
                if(category==5)Check(app.UI.PopMidiButton.gameObject.activeInHierarchy && app.UI.ImportMidiButton.interactable,"Viva la Vida is an import entry, not a fake playable song");
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,"catalog-"+(category==1?"piano":category==2?"violin":"pop")+".png"));yield return new WaitForSeconds(.1f);
            }
            app.UI.CategoryButtons[1].onClick.Invoke();yield return null;
            var targetButton=app.UI.LevelButtons[5];var rect=(RectTransform)targetButton.transform;
            var point=RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,rect.TransformPoint(rect.rect.center));var pointer=new PointerEventData(EventSystem.current){position=point,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Check(hits.Count>0 && hits[0].gameObject.GetComponentInParent<UnityEngine.UI.Button>()==targetButton,"classical song row is actually clickable through the scroll viewport");
            ExecuteEvents.Execute(targetButton.gameObject,pointer,ExecuteEvents.pointerClickHandler);Check(app.SelectedSongIndex==5 && !app.UI.LibraryVisible,"song click selects Fur Elise and closes the library");
            var heard=new List<int>();Action<int,bool,double,float,float,bool> capture=(s,t,a,g,d,h)=>{if(!h)heard.Add(s);};app.Audio.VoiceScheduled+=capture;
            var audioCapture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();AudioListener.GetOutputData(new float[8192],0);
            try {
                foreach(string id in new[]{"fur-elise","spring","jingle-bells","ukko-nooa","czardas"}) {
                    int index=Array.FindIndex(BloomSongs.All,s=>s.Id==id);app.SelectSong(index);app.SetHarmony(false);audioCapture.Begin();app.StartDemo();heard.Clear();double timeout=AudioSettings.dspTime+app.Challenge.Chart.Onsets[2]+3;
                    while(heard.Count==0 && AudioSettings.dspTime<timeout)yield return null;yield return new WaitForSeconds(.3f);
                    var samples=new float[8192];AudioListener.GetOutputData(samples,0);int pitch=app.SelectedSong.Semitones[0];
                    Check(Energy(samples,pitch)>.0001 && Energy(samples,pitch)>1.5*Math.Max(Energy(samples,pitch-1),Energy(samples,pitch+1)),"actual audio matches the original octave and pitch for "+id);
                    while(heard.Count<3 && AudioSettings.dspTime<timeout)yield return null;
                    Check(heard.Count>=3 && heard.Take(3).SequenceEqual(app.SelectedSong.Semitones.Take(3)),"actual scheduled demo pitches follow "+id);yield return new WaitForSeconds(.25f);audioCapture.Save(Path.Combine(folder,"Audio","catalog-"+id+".wav"));app.StopPlayback();
                }
                string path=Path.Combine(folder,"catalog-import.mid");File.WriteAllBytes(path,Fixture());int added=app.UI.ImportMidiPath(path,"Original imported test");
                Check(added>=original && BloomSongs.All.Length==original+1 && app.SelectedSongIndex==added,"UI import adds a playable selected song");
                Check(app.UI.ImportMidiPath(path,"Original imported test")==added && BloomSongs.All.Length==original+1,"reimport deduplicates by content");
                app.UI.ImportMidiPath(path,"Viva la Vida","Pop");app.UI.BrowseSongsButton.onClick.Invoke();app.UI.CategoryButtons[7].onClick.Invoke();yield return null;
                Check(app.UI.LevelButtons.Count(b=>b.gameObject.activeInHierarchy)==5 && !app.UI.PopMidiButton.gameObject.activeInHierarchy && BloomCatalog.MainRank(app.SelectedSong)==3,"Viva MIDI import replaces the placeholder with a playable Level 3 slot");
                int christmas=Array.FindIndex(BloomSongs.All,s=>s.Id=="jingle-bells");Check(BloomCatalog.NextSong(christmas)==added && BloomSongs.All[BloomCatalog.NextSong(added)].Id=="ukko-nooa","imported Level 3 joins the main Next song progression");
                app.UI.CloseSongLibrary();app.Guide=true;heard.Clear();app.Challenge.StartRun();while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.03)yield return null;
                int first=app.Challenge.Engine.Expected;app.TriggerNote(first);yield return new WaitForSeconds(.1f);
                Check(app.Challenge.Engine.Hits==1 && heard.Count>0 && heard.Last()==0,"imported MIDI challenge judges the expected gesture and plays C4 / hits="+app.Challenge.Engine.Hits+" pitches="+string.Join(",",heard));app.Challenge.Cancel();
                app.NewTake();app.Guide=true;heard.Clear();foreach(int key in app.SelectedSong.Notes){app.TriggerNote(key);yield return new WaitForSeconds(.1f);}
                Check(heard.SequenceEqual(new[]{0,2,3}),"guided imported melody plays its original chromatic pitches");
                heard.Clear();app.StartReplay();yield return new WaitForSeconds(1);
                Check(heard.SequenceEqual(new[]{0,2,3}),"recorded MIDI replay retains chromatic pitches and octaves");
                var octaves=new BloomSong(2,"Octave feedback test","Original fixture",new[]{0,0},new[]{1d,1},1,.55,.22,id:"octave-feedback-test",pitches:new[]{0,12});
                app.SelectSong(BloomSongs.Add(octaves));app.NewTake();app.Guide=true;app.TriggerNote(0);yield return null;
                Check(app.KeyLabel(0)=="C4","current feedback keeps the played octave while the next target uses the same zone");
                yield return new WaitForSeconds(.4f);Check(app.KeyLabel(0)=="C5","next-octave label appears after the feedback interval");
                app.NewTake();app.SelectSong(0);app.Guide=true;app.SetHarmony(true);
                Debug.Log("BLOOM_CATALOG_PASS main five, 18 built-ins, original pitches, MIDI import, tempo, deduplication, demo, challenge and replay");
            } finally {app.Audio.VoiceScheduled-=capture;}
        }
        public static IEnumerator RunViva(BloomApp app,string folder) {
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,Application.isEditor?"../Reference/Scores/viva-la-vida-demo.mid":"../../../Reference/Scores/viva-la-vida-demo.mid"));
            int index=app.UI.ImportMidiPath(path,"Viva la Vida","Pop",5,38,"Coldplay / Hit Trax demo",BloomCatalog.VivaSource);
            var song=app.SelectedSong;var chart=app.Challenge.Chart;
            Check(song.Notes.Length==29 && song.Semitones.Take(9).SequenceEqual(new[]{5,5,5,3,5,7,7,7,3}),"real Viva uses the 29-note chorus on Vocal Guide track 5");
            var restored=BloomMidi.Parse(File.ReadAllBytes(path),song.Title,3,"Pop",maxNotes:29,preferredTrack:5,startNote:38);
            Check(restored.Id==song.Id && restored.Semitones.SequenceEqual(song.Semitones),"restoring explicit melody-track settings preserves Viva pitches");
            app.UI.BrowseSongsButton.onClick.Invoke();app.UI.CategoryButtons[7].onClick.Invoke();yield return null;
            Check(app.UI.LevelButtons.Count(b=>b.gameObject.activeInHierarchy)==5 && !app.UI.PopMidiButton.gameObject.activeInHierarchy,"all five main songs are playable after real Viva import");
            var target=app.UI.LevelButtons[index];var rect=(RectTransform)target.transform;
            var point=RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,rect.TransformPoint(rect.rect.center));var pointer=new PointerEventData(EventSystem.current){position=point,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Check(hits.Count>0 && hits[0].gameObject.GetComponentInParent<UnityEngine.UI.Button>()==target,"real Viva main row receives pointer clicks");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"main-five-with-viva.png"));yield return new WaitForSeconds(.2f);
            ExecuteEvents.Execute(target.gameObject,pointer,ExecuteEvents.pointerClickHandler);Check(app.SelectedSongIndex==index && !app.UI.LibraryVisible,"clicking Viva selects the imported real melody");
            var engine=new BloomChallengeEngine();engine.Start(chart,0);
            for(int i=0;i<song.Notes.Length;i++)engine.Submit(song.Notes[i],engine.Origin+chart.Onsets[i]);
            Check(engine.Result.Score==10000 && engine.Result.Stars==5,"all real Viva notes can complete the challenge at air-piano tempo");
            var heard=new List<int>();Action<int,bool,double,float,float,bool> collect=(pitch,timbre,at,gain,duration,harmony)=>{if(!harmony)heard.Add(pitch);};app.Audio.VoiceScheduled+=collect;
            var audio=app.Audio.gameObject.AddComponent<BloomAudioCapture>();app.SetHarmony(false);AudioListener.GetOutputData(new float[8192],0);
            try {
                audio.Begin();app.StartDemo();double deadline=AudioSettings.dspTime+chart.Onsets[2]+3;
                while(heard.Count==0 && AudioSettings.dspTime<deadline)yield return null;yield return new WaitForSeconds(.3f);
                var samples=new float[8192];AudioListener.GetOutputData(samples,0);
                Debug.Log("BLOOM_VIVA_AUDIO F4="+Energy(samples,5)+" E4="+Energy(samples,4)+" Fs4="+Energy(samples,6)+" scheduled="+string.Join(",",heard)+" "+app.Audio.Diagnostics());
                Check(Energy(samples,5)>.0001 && Energy(samples,5)>1.5*Math.Max(Energy(samples,4),Energy(samples,6)),"actual Viva audio starts at source F4");
                while(heard.Count<3 && AudioSettings.dspTime<deadline)yield return null;
                Check(heard.Take(3).SequenceEqual(song.Semitones.Take(3)),"real Viva demo schedules the source melody");audio.Save(Path.Combine(folder,"Audio","viva-real-demo.wav"));app.StopPlayback();
                app.NewTake();app.Guide=true;heard.Clear();foreach(int zone in song.Notes.Take(9)){app.TriggerNote(zone);yield return new WaitForSeconds(.12f);}
                Check(heard.SequenceEqual(song.Semitones.Take(9)),"Viva guided playing retains original flats and octaves");
                heard.Clear();app.StartReplay();yield return new WaitForSeconds(1.8f);Check(heard.SequenceEqual(song.Semitones.Take(9)),"Viva replay matches the actual played notes");
                app.StopPlayback();app.NewTake();app.Challenge.StartRun();while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.03)yield return null;
                app.TriggerNote(app.Challenge.Engine.Expected);yield return new WaitForSeconds(.1f);Check(app.Challenge.Engine.Hits==1,"real Viva challenge accepts the correct first gesture");app.Challenge.Cancel();
                Debug.Log("BLOOM_VIVA_PASS real demo chorus / Vocal Guide / 29 notes / UI / pitch / guide / replay / challenge / seconds="+chart.Duration.ToString("F2"));
            } finally {app.Audio.VoiceScheduled-=collect;}
        }
    }
}
