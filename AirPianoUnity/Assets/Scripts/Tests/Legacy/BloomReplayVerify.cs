using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DesertBloom
{
    public static class BloomReplayVerify
    {
        public static IEnumerator Run(BloomApp app) {
            var sounded=new List<BloomApp.SoundedNote>();
            Action<BloomApp.SoundedNote> collect=sounded.Add;app.NoteSounded+=collect;
            try {
                app.NewTake();app.Guide=false;app.SetScale(0);app.SetTuning(false);app.Harmony=false;
                int voices=app.Audio.Played;
                app.TriggerNote(2);yield return new WaitForSeconds(.12f);
                app.TriggerNote(2);yield return new WaitForSeconds(.12f);
                app.TriggerNote(2);yield return new WaitForSeconds(1.2f);
                Require(sounded.Count==3 && app.Audio.Played-voices==3,"three rapid repeated notes each schedule and reach their own onset");

                app.NewTake();sounded.Clear();app.Harmony=false;voices=app.Audio.Played;
                for(int i=0;i<20;i++)app.TriggerNote(2);
                yield return new WaitForSeconds(.05f);
                Require(app.Falling.Count==0 && sounded.Count==20,"all twenty instant notes sound without falling-petal delays");
                yield return new WaitForSeconds(1.2f);
                Require(sounded.Count==20 && app.Audio.Played-voices==20,"visual trimming and petal-mode switch do not drop notes");

                app.NewTake();app.SelectSong(1);sounded.Clear();app.Harmony=true;voices=app.Audio.Played;
                app.UI.DemoButton.onClick.Invoke();
                double deadline=AudioSettings.dspTime+app.Challenge.Chart.Duration+4;
                while(app.Replay && AudioSettings.dspTime<deadline)yield return null;
                Require(!app.Replay && sounded.Count==BloomData.Ode.Length,"full Ode demonstration reaches all thirty note onsets");
                Require(app.Audio.Played-voices==BloomData.Ode.Length+2*BloomHarmony.AttackCount(1),"demo preserves every melody note with quiet phrase accompaniment");
                for(int i=0;i<sounded.Count;i++) {
                    Require(sounded[i].Source==BloomApp.NoteSource.Demo && sounded[i].Note==BloomData.Ode[i] && sounded[i].Settings.Harmony,"demo note "+(i+1)+" matches score and harmony setting");
                    if(i>0)Require(Math.Abs((sounded[i].DspTime-sounded[i-1].DspTime)-(app.Challenge.Chart.Onsets[i]-app.Challenge.Chart.Onsets[i-1]))<.04,"demo preserves repeated-note rhythm "+(i+1));
                }
                Require(app.RecordedCount==0,"demo does not record itself");

                app.NewTake();sounded.Clear();app.SetScale(1);app.SetTuning(true);app.Harmony=true;
                voices=app.Audio.Played;
                app.TriggerNote(2);yield return new WaitForSeconds(.17f);
                app.TriggerNote(2);yield return new WaitForSeconds(.28f);
                app.SetScale(2);app.SetTuning(false);app.Harmony=false;
                app.TriggerNote(4);yield return new WaitForSeconds(1.3f);
                Require(sounded.Count==3 && app.RecordedCount==3,"capture three live events across settings and mode changes");
                int liveVoices=app.Audio.Played-voices;
                var live=new List<BloomApp.SoundedNote>(sounded);live.Sort((a,b)=>a.DspTime.CompareTo(b.DspTime));
                sounded.Clear();app.ResetPerformance();app.SetScale(0);app.SetTuning(false);app.Harmony=true;
                voices=app.Audio.Played;app.UI.ReplayButton.onClick.Invoke();
                Require(app.TakeReplay && !app.Demo,"Replay my playing selects the captured performance");
                deadline=AudioSettings.dspTime+5;
                while(app.Replay && AudioSettings.dspTime<deadline)yield return null;
                sounded.Sort((a,b)=>a.DspTime.CompareTo(b.DspTime));
                Require(!app.Replay && sounded.Count==live.Count && app.RecordedCount==3,"replay neither loses notes nor records itself");
                Require(app.Audio.Played-voices==liveVoices,"recorded replay preserves harmony voice count");
                for(int i=0;i<live.Count;i++) {
                    var a=live[i];var b=sounded[i];
                    Require(b.Source==BloomApp.NoteSource.Take && a.Note==b.Note && a.Settings.Scale==b.Settings.Scale && a.Settings.Tuning==b.Settings.Tuning && a.Settings.Harmony==b.Settings.Harmony && a.Settings.HarmonyRoot==b.Settings.HarmonyRoot && a.Settings.HarmonyAttack==b.Settings.HarmonyAttack && a.Settings.NoteSeconds==b.Settings.NoteSeconds,"recorded replay preserves note and sound settings "+(i+1));
                    Require(Math.Abs((a.DspTime-live[0].DspTime)-(b.DspTime-sounded[0].DspTime))<.04,"recorded replay preserves actual onset spacing "+(i+1));
                }
                app.TriggerNote(0);Require(app.RecordedCount==1,"playing after replay starts a new take");

                app.NewTake();sounded.Clear();app.Harmony=true;app.StartDemo();yield return new WaitForSeconds(.2f);
                int soundedBeforeStop=sounded.Count;app.StopPlayback();voices=app.Audio.Played;yield return new WaitForSeconds(1.2f);
                Require(!app.Replay && app.PendingCount==0 && sounded.Count==soundedBeforeStop && app.Audio.Played==voices,"stop cancels future demo notes and queued sounds");
                app.NewTake();Require(!app.StartReplay() && !app.Replay,"empty performance never falls back to the demo");
                app.SetScale(0);app.SetTuning(false);app.Harmony=true;
                Debug.Log("BLOOM_REPLAY_PASS rapid repeats, visual cap, complete thirty-note score, shared harmony, captured timing/settings, replay isolation, cancellation");
            }
            finally {app.NoteSounded-=collect;}
        }
        static void Require(bool condition,string message) {
            if(!condition){Debug.LogError("BLOOM_REPLAY_FAIL "+message);Application.Quit(2);throw new Exception(message);}
            Debug.Log("BLOOM_REPLAY_CHECK "+message);
        }
    }
}
