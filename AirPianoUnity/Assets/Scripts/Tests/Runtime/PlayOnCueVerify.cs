using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DesertBloom {
    public static class PlayOnCueVerify {
        static void Check(bool valid,string text){if(!valid)throw new Exception("PLAY_ON_CUE_FAIL "+text);Debug.Log("PLAY_ON_CUE_CHECK "+text);}
        public static IEnumerator SlowRun(BloomApp app,string folder){
            // Jump far beyond the original song end without waiting in wall time.
            foreach(var song in BloomSongs.All){
                var e=new BloomChallengeEngine();e.Start(new BloomChart(song,new BloomAirProfile(),2),0);
                e.Tick(e.Origin+e.Chart.Duration+60);e.Tick(e.Origin+e.Chart.Duration+120);
                Check(e.Active && e.Index==0 && e.Misses==1 && e.Result==null,"idle past song end retains first note "+song.Id);
                while(e.Expected>=0){int before=e.Index;double at=e.Due+song.GoodWindow+10;
                    e.Submit(e.Expected,at);
                    Check(e.Index==before+1 && e.Perfect==0 && e.Good==0,"late input consumes exactly one note without credit");
                }
                Check(e.Result.Completed && e.Misses==song.Notes.Length && e.Score==0,"all late notes played before zero-score completion "+song.Id);
            }
            var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
            var heard=new List<BloomApp.SoundedNote>();Action<BloomApp.SoundedNote> listen=heard.Add;app.NoteSounded+=listen;
            try{
                for(int n=0;n<5;n++){
                    app.NewTake();app.SetTheme(n%2==0?BloomTheme.Flowers:BloomTheme.Dino);while(app.SceneNavigation.IsLoading)yield return null;
                    app.SelectSong(n);app.Challenge.SetSpeed(2);app.UseOriginalSound();heard.Clear();
                    var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();capture.Begin();app.Challenge.StartRun();
                    var song=app.SelectedSong;var e=app.Challenge.Engine;int late=0;
                    for(int i=0;i<song.Notes.Length;i++){
                        bool pause=i==0 || i==song.Notes.Length/2 || i==song.Notes.Length-1;
                        if(pause){
                            double at=e.Due+song.GoodWindow+1;
                            while(AudioSettings.dspTime<at)yield return null;
                            Check(e.Active && e.Index==i && e.PendingMiss && e.Result==null && !app.UI.ResultPanelVisible,"first/middle/final pause never skips or ends "+song.Id+" #"+i);
                            late++;
                        }
                        int key=-1;double limit=AudioSettings.dspTime+8;
                        while(key<0 && AudioSettings.dspTime<limit){yield return new WaitForEndOfFrame();key=Enumerable.Range(0,7).Where(k=>app.UI.KeyState(k)==BloomKeyState.Target).DefaultIfEmpty(-1).First();}
                        Check(key==song.Notes[i],"visible retained target is next source note");
                        yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);
                        Check(e.Index==i+1 && app.RecordedCount==i+1,"slow click advances and sounds exactly one note");
                    }
                    yield return new WaitForSeconds(.6f);
                    Check(e.Result!=null && e.Result.Completed && e.Misses==late && e.Hits==song.Notes.Length-late,"only actually late beats receive Miss "+song.Id);
                    Check(heard.Count==song.Notes.Length && heard.Select(x=>x.Settings.MelodyPitch).SequenceEqual(song.Semitones),"slow full-song audio has no skipped/extra/reordered notes "+song.Id);
                    Check(capture.Save(Path.Combine(folder,"Audio","SlowPlay",song.Id+".wav"))>0,"actual slow melody recorded");UnityEngine.Object.Destroy(capture);
                    Debug.Log("SLOW_PLAY_SONG_PASS "+song.Id+" notes="+heard.Count+" misses="+late+" score="+e.Score);
                }
                app.NewTake();Debug.Log("SLOW_PLAY_PASS five real songs / first-middle-final pauses / no automatic finish / late beats zero credit");
            }finally{app.NoteSounded-=listen;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
        }
        public static IEnumerator Run(BloomApp app,string folder){
            var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
            var heard=new List<BloomApp.SoundedNote>();Action<BloomApp.SoundedNote> listen=heard.Add;app.NoteSounded+=listen;
            try {
                foreach(var theme in new[]{BloomTheme.Flowers,BloomTheme.Dino})for(int songIndex=0;songIndex<5;songIndex++){
                    app.NewTake();app.SetTheme(theme);while(app.SceneNavigation.IsLoading)yield return null;
                    app.SelectSong(songIndex);app.Challenge.SetSpeed(2);app.UseOriginalSound();heard.Clear();
                    var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();capture.Begin();
                    app.Challenge.StartRun();var song=app.SelectedSong;int presses=0;double deadline=AudioSettings.dspTime+app.Challenge.Chart.Duration+12;
                    while(app.Challenge.Active && AudioSettings.dspTime<deadline){
                        yield return new WaitForEndOfFrame();
                        if(!app.Challenge.Active)break;
                        // Select only from the visible keyboard cue, not the chart's expected key.
                        int key=Enumerable.Range(0,7).Where(k=>app.UI.KeyState(k)==BloomKeyState.Target).DefaultIfEmpty(-1).First();
                        if(key<0){yield return null;continue;}
                        Check(app.Challenge.Engine.IsInputWindowOpen(AudioSettings.dspTime),"every click prompt is inside an accepted input window");
                        if(theme==BloomTheme.Dino)Check(app.Dino.HighlightedKey==key,"apple and key agree on actionable target");
                        int before=app.Challenge.Engine.Index;
                        yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);presses++;
                        Check(app.Challenge.Engine.Index==before+1 && app.RecordedCount==presses,"one prompted click advances exactly one musical note");
                    }
                    yield return new WaitForSeconds(.35f);
                    Check(app.Challenge.Engine.Result!=null && app.Challenge.Engine.Result.Completed && app.Challenge.Engine.Hits==song.Notes.Length && app.Challenge.Engine.Misses==0,"complete cue-driven song without stalled or skipped notes "+theme+" "+song.Id);
                    Check(presses==song.Notes.Length && heard.Count==song.Notes.Length && heard.All(n=>n.Source==BloomApp.NoteSource.Live),"no repeated warmup or extra melody sounds");
                    Check(heard.Select(n=>n.Settings.MelodyPitch).SequenceEqual(song.Semitones),"heard melody exactly matches original score "+song.Id);
                    Check(capture.Save(Path.Combine(folder,"Audio","PlayOnCue",theme+"-"+song.Id+".wav"))>0,"actual listener output captured");UnityEngine.Object.Destroy(capture);
                    Debug.Log("PLAY_ON_CUE_SONG_PASS "+theme+" "+song.Id+" notes="+presses+" score="+app.Challenge.Engine.Score);
                }
                app.NewTake();app.SelectSong(0);Debug.Log("PLAY_ON_CUE_PASS five complete songs in both scenes / follow visible highlights / one click one note / actual audio / exact source melody");
            }finally{app.NoteSounded-=listen;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
        }
    }
}
