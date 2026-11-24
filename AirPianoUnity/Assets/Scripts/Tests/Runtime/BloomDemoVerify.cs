using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
 public static class BloomDemoVerify {
  static void Check(bool ok,string text){if(!ok)throw new Exception("BLOOM_DEMO_FAIL "+text);Debug.Log("BLOOM_DEMO_CHECK "+text);}
  public static IEnumerator Run(BloomApp app,string folder){
   var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   var heard=new List<BloomApp.SoundedNote>();Action<BloomApp.SoundedNote> listen=n=>{if(n.Source==BloomApp.NoteSource.Demo)heard.Add(n);};app.NoteSounded+=listen;
   try {
    app.UI.DismissMenus();app.NewTake();app.SelectSong(0);app.SetTheme(BloomTheme.Dino);app.UseOriginalSound();app.Challenge.SetSpeed(2);app.SetGuide(false);
    foreach(int key in new[]{0,3,6}){app.TriggerNote(key);yield return new WaitForSeconds(.08f);}var saved=app.RecordedNotes.ToArray();heard.Clear();
    yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);Check(app.Demo && !app.Challenge.Active && app.RecordedCount==3 && !app.UI.SpeedButton.interactable,"Demo starts, preserves recording, locks speed and does not start scoring");
    double deadline=AudioSettings.dspTime+5;while(heard.Count<3 && AudioSettings.dspTime<deadline)yield return null;
    Check(heard.Count>=3 && app.GuideStep>0 && app.Dino.SceneStatus=="DEMO","demonstration advances music, guide and explicit scene state");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Demo-Orchard.png"));yield return null;yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);int stopped=heard.Count;
    Check(!app.Replay && app.PendingCount==0 && app.GuideStep==0 && app.Readout=="Demo stopped","Stop Demo returns guide to beginning and clears scheduled notes");yield return new WaitForSeconds(.4f);
    Check(heard.Count==stopped && app.Dino.ActiveFlights==0 && app.RecordedNotes.SequenceEqual(saved),"no delayed demo notes or apple flights, recording preserved");
    heard.Clear();yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);deadline=AudioSettings.dspTime+5;while(heard.Count<3 && AudioSettings.dspTime<deadline)yield return null;
    int step=app.GuideStep,keyAt=app.SelectedSong.Notes[step],pitch=app.SelectedSong.Semitones[step];
    yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[keyAt]);Check(!app.Replay && app.RecordedCount==1 && app.RecordedNotes[0].Settings.MelodyPitch==pitch && app.GuideStep==(step+1)%app.SelectedSong.Notes.Length,"manual takeover keeps current demo pitch and guide step, records only the live key");
    stopped=heard.Count;yield return new WaitForSeconds(.35f);Check(heard.Count==stopped,"manual takeover cancels the remaining demo");
    for(int i=0;i<4;i++)yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);
    Check(!app.Replay && app.PendingCount==0,"rapid repeated Demo clicks alternate start/stop without stacking songs");
    yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);yield return BloomControlVerify.Click(app,pointer,app.UI.BrowseSongsButton);Check(!app.Replay && app.UI.LibraryVisible,"song selection stops demonstration");yield return BloomControlVerify.Click(app,pointer,app.UI.LevelButtons[1]);Check(app.SelectedSong.Level==2 && app.PendingCount==0,"new song selected without leftover demo");
    app.NewTake();app.Challenge.StartRun();yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);Check(app.Demo && !app.Challenge.Active && !app.Challenge.ResultsVisible,"Demo exits challenge countdown cleanly without a result overlay");yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);
    // Full excerpts, rather than only checking that their first few notes sound.
    for(int song=0;song<BloomSongs.All.Length;song++){
     app.NewTake();app.SelectSong(song);app.Challenge.SetSpeed(2);app.SetInstrument((BloomInstrument)(song%3));app.UseOriginalSound();app.SetTheme(song%2==0?BloomTheme.Dino:BloomTheme.Flowers);heard.Clear();
     var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();capture.Begin();var score=app.SelectedSong;var chart=app.Challenge.Chart;var instrument=app.Instrument;
     yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);deadline=AudioSettings.dspTime+chart.Duration+3;
     while(app.Demo && AudioSettings.dspTime<deadline)yield return null;yield return null;yield return null;
     Check(!app.Replay && heard.Count==score.Notes.Length && app.PendingCount==0 && app.RecordedCount==0,"complete demo plays every note once with no recording: "+score.Id);
     File.WriteAllLines(Path.Combine(folder,"Demo-"+score.Id+"-timing.csv"),new[]{"index,pitch,expectedPitch,instrument,timingErrorSeconds"}.Concat(heard.Select((n,i)=>i+","+n.Settings.MelodyPitch+","+score.Semitones[i]+","+n.Settings.Instrument+","+((n.DspTime-heard[0].DspTime)-chart.Onsets[i]).ToString("F6",System.Globalization.CultureInfo.InvariantCulture))));
     for(int i=0;i<heard.Count;i++){double error=(heard[i].DspTime-heard[0].DspTime)-chart.Onsets[i];Check(heard[i].Settings.MelodyPitch==score.Semitones[i] && heard[i].Settings.Instrument==instrument && Math.Abs(error)<.04,"correct source pitch, chosen instrument and tempo "+score.Id+" #"+i+" pitch="+heard[i].Settings.MelodyPitch+" expected="+score.Semitones[i]+" instrument="+heard[i].Settings.Instrument+" delta="+error.ToString("F6"));}
     Check(app.GuideStep==0 && app.Readout=="Demo finished" && app.UI.DemoButton.GetComponentInChildren<TMPro.TMP_Text>().text=="Demo / P","natural end returns button, guide and status to idle: "+score.Id);
     capture.Save(Path.Combine(folder,"Audio","DemoReview",score.Id+".wav"));UnityEngine.Object.Destroy(capture);
    }
    app.SetTheme(BloomTheme.Dino);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Demo-Finished.png"));yield return new WaitForSeconds(.1f);app.NewTake();app.SelectSong(0);app.Challenge.SetSpeed(1);
    Debug.Log("BLOOM_DEMO_PASS start-stop / rapid clicks / preserved recording / manual takeover / song change / challenge exit / five complete demos / three instruments / exact source pitches and timing / clean natural end");
   }finally{app.NoteSounded-=listen;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
