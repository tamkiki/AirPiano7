using System;
using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace DesertBloom
{
    public static class BloomChallengeVerify
    {
        public static void VerifyRules() {
            var profile=new BloomAirProfile();
            BloomCatalog.Initialize();Require(BloomSongs.All.Length>=14,"expanded categorized catalog exists");
            Require(BloomData.Intervals[BloomSongs.MajorScale][3]==5 && BloomData.Notes[BloomSongs.MajorScale][3]=="F","song mode uses natural F, not the former Lydian F sharp");
            double[] windows={.65,.55,.45,.38,.32};
            foreach(var song in BloomSongs.All) {
                var chart=new BloomChart(song,profile);
                Require(song.Level>=1 && song.Level<=5 && Math.Abs(song.GoodWindow-windows[song.Level-1])<.001,"timing precision matches difficulty for "+song.Title);
                for(int i=1;i<song.Notes.Length;i++)Require(chart.Onsets[i]-chart.Onsets[i-1]+.000001>=profile.RequiredSeconds(song.Notes[i-1],song.Notes[i],song.Level),"hardware movement budget L"+song.Level+" note "+(i+1),false);
                var engine=new BloomChallengeEngine();engine.Start(chart,100);
                var parser=new BloomProtocol();var gate=new BloomNoteGate();int accepted=0;
                for(int i=0;i<song.Notes.Length;i++) {
                    double now=engine.Origin+chart.Onsets[i]+profile.ArduinoOffsetSeconds;
                    string line="NOTE,"+song.Notes[i]+","+(31.5+21*song.Notes[i]).ToString("F1",CultureInfo.InvariantCulture)+"\n";
                    Action<int> accept=n=>gate.Receive(n,note=>{accepted++;engine.Submit(note,now,profile.ArduinoOffsetSeconds);});
                    parser.Feed("NOTE,-1,-1\n"+line.Substring(0,4),accept);parser.Feed(line.Substring(4)+line,accept);
                }
                Require(accepted==song.Notes.Length && engine.State==BloomRunState.Complete && engine.Result.Score==100 && engine.Result.Stars==5 && engine.MaxCombo==song.Notes.Length,"serial release/reentry, all notes, S grade and five stars L"+song.Level);
                Debug.Log("BLOOM_LEVEL_PROFILE level="+song.Level+" notes="+song.Notes.Length+" zones="+chart.ZoneCount+" maxJumpCm="+(chart.MaxJump*profile.ZoneWidthCm)+" beatSeconds="+chart.BeatSeconds.ToString("F3",CultureInfo.InvariantCulture)+" duration="+chart.Duration.ToString("F2",CultureInfo.InvariantCulture));
            }
            var chart2=new BloomChart(BloomSongs.All[1],profile);var run=new BloomChallengeEngine();run.Start(chart2,0);
            run.Submit(6,0);Require(run.Hits==0 && run.Wrong==0,"countdown does not grade input");
            run.Submit(6,run.Origin);Require(run.Wrong==1 && run.Index==0 && run.Feedback.Contains("expected key 3"),"wrong note warns without consuming the target");
            run.Submit(2,run.Origin);Require(run.Hits==1 && run.Combo==1,"correct retry progresses after a wrong note");
            double missed=run.Due+chart2.Song.GoodWindow+.01;run.Tick(missed);run.Tick(missed);
            Require(run.Misses==1 && run.Combo==0 && run.Index==2,"miss processing is idempotent and breaks combo");
            run.EndEarly();Require(!run.Result.Completed && run.Result.Stars==0 && run.Hits+run.Misses==chart2.Song.Notes.Length,"ending early accounts for remaining notes and awards no stars");

            var high=new BloomChart(BloomSongs.All[4],profile);run=new BloomChallengeEngine();run.Start(high,0);run.Submit(0,run.Origin);
            run.Submit(1,run.Due-high.Song.PerfectWindow-.1);Require(run.Wrong==0 && run.Index==1 && run.Judgment==BloomJudgment.Travel,"intermediate travel zones are not penalized");
            run.Submit(2,run.Due);Require(run.Wrong==1 && run.Index==1,"wrong zone at the beat is penalized");
            run=new BloomChallengeEngine();run.Start(high,0);run.Submit(0,run.Origin+.45,.45);
            Require(run.Perfect==1 && run.Misses==0,"calibrated serial offset is applied before late-note expiry");
            run=new BloomChallengeEngine();run.Start(chart2,0);
            foreach(int note in chart2.Song.Notes)run.Submit(note,run.Origin);
            Require(run.Result.Stars<5 && run.Good>0,"rushing correct notes cannot earn a perfect rhythm grade");
            run=new BloomChallengeEngine();run.Start(chart2,0);run.Tick(run.Origin+chart2.Duration+2);
            Require(run.Result.Score==0 && run.Result.Misses==chart2.Song.Notes.Length,"a fully missed run produces a complete zero-score result");
            Debug.Log("BLOOM_GAME_RULES_PASS five charts, sensor budgets, serial release/reentry, errors, misses, combo, timing, grades, stars");
        }
        public static IEnumerator RunScene(BloomApp app,string folder) {
            // This driver injects packets locally, without a serial device or sensor delay.
            // Compensated hardware arrivals are tested separately by VerifyRules.
            float previousOffset=app.Challenge.arduinoOffsetSeconds;app.Challenge.arduinoOffsetSeconds=0;
            var best=new int[5];for(int i=0;i<5;i++)best[i]=app.Challenge.BestScore(i+1);
            for(int i=0;i<5;i++){app.UI.LevelButtons[i].onClick.Invoke();Require(app.SelectedSongIndex==i && app.Scale==BloomSongs.MajorScale,"level button selects the song and natural-major notes "+(i+1));}
            app.UI.LevelButtons[0].onClick.Invoke();app.UI.StartRunButton.onClick.Invoke();
            Require(app.Challenge.Active && app.Challenge.Engine.State==BloomRunState.Countdown,"start button enters a three-second instant-response challenge");
            int recorded=app.RecordedCount;app.TriggerNote(6);
            Require(app.RecordedCount==recorded && app.Challenge.Engine.Wrong==0,"countdown input is excluded from recording and scoring");
            yield return null;ScreenCapture.CaptureScreenshot(Path.Combine(folder,"game-countdown.png"));
            var engine=app.Challenge.Engine;var chart=app.Challenge.Chart;var parser=new BloomProtocol();var gate=new BloomNoteGate();
            int leadNotes=0;Action<BloomApp.SoundedNote> collect=n=>{if(n.Source==BloomApp.NoteSource.Live)leadNotes++;};app.NoteSounded+=collect;
            try {
                for(int i=0;i<chart.Song.Notes.Length;i++) {
                    double due=engine.Origin+chart.Onsets[i]+app.Challenge.arduinoOffsetSeconds;
                    while(AudioSettings.dspTime<due)yield return null;
                    Action<int> accept=n=>{app.Challenge.UpdateZone(n);gate.Receive(n,note=>app.TriggerNote(note,true));};
                    if(i==0) {
                        parser.Feed("NOTE,-1,-1\nNOTE,6,157.5\n",accept);
                        Require(engine.Wrong==1 && engine.Index==0,"live serial wrong note displays a corrective prompt");
                        // The dedicated feedback tests capture the red key. Do not block the
                        // real-time scoring path on a screenshot readback before the retry.
                    }
                    string line="NOTE,"+chart.Song.Notes[i]+","+(31.5+21*chart.Song.Notes[i]).ToString("F1",CultureInfo.InvariantCulture)+"\n";
                    parser.Feed("NOTE,-1,-1\n"+line+line,accept);
                    Require(engine.Index==i+1 && engine.Hits==i+1,"live serial note progresses exactly once "+(i+1)+" hits="+engine.Hits+" misses="+engine.Misses+" index="+engine.Index);
                }
                yield return new WaitForSeconds(.3f);
                Require(engine.State==BloomRunState.Complete && app.Challenge.ResultsVisible && app.UI.ResultPanelVisible,"completed song opens the evaluation panel");
                Require(engine.Result.Hits==chart.Song.Notes.Length && engine.Result.Wrong==1 && engine.Result.Misses==0 && engine.Result.Stars==4 && engine.Result.Grade=="A","scene result evaluates the injected mistake and full performance");
                Require(leadNotes==chart.Song.Notes.Length+1 && app.RecordedCount==chart.Song.Notes.Length+1,"played run records all correct and wrong committed notes without held-note duplicates");
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,"game-result.png"));yield return new WaitForSeconds(.3f);
                for(int i=0;i<5;i++)Require(app.Challenge.BestScore(i+1)==best[i],"verification does not overwrite user best scores "+(i+1));
            } finally {app.NoteSounded-=collect;app.Challenge.arduinoOffsetSeconds=previousOffset;}
            app.Challenge.HideResults();Require(app.StartReplay() && !app.Challenge.Active,"run recording can be replayed without scoring itself");
            yield return new WaitForSeconds(.2f);app.StopPlayback();
            app.Challenge.StartRun();app.Challenge.EndRun();yield return null;
            Require(app.Challenge.ResultsVisible && !app.Challenge.Engine.Result.Completed && app.Challenge.Engine.Result.Stars==0,"ending a scene run early shows an unranked evaluation");
            app.SelectSong(0);app.NewTake();
            Debug.Log("BLOOM_GAME_SCENE_PASS five selectors, countdown, serial input, red error prompt, complete song, A rating, four stars, recording, best-score isolation, early end");
        }
        static void Require(bool condition,string message,bool log=true) {
            if(!condition){Debug.LogError("BLOOM_GAME_FAIL "+message);if(Application.isPlaying)Application.Quit(2);throw new Exception(message);}
            if(log)Debug.Log("BLOOM_GAME_CHECK "+message);
        }
    }
}
