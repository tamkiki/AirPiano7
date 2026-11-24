using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace DesertBloom {
 public static class BloomDinoVerify {
  static void Check(bool ok,string text){if(!ok){Application.Quit(2);throw new Exception("BLOOM_DINO_FAIL "+text);}Debug.Log("BLOOM_DINO_CHECK "+text);}
  public static IEnumerator Run(BloomApp app,string folder){
   var module=UnityEngine.EventSystems.EventSystem.current.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   var buttons=new[]{app.UI.FlowerThemeButton,app.UI.DinoThemeButton};var keys=app.UI.PianoKeys.Select(k=>k.transform.position).ToArray();
   var heard=new List<BloomApp.SoundedNote>();Action<BloomApp.SoundedNote> listen=heard.Add;app.NoteSounded+=listen;
   try {
    app.SelectSong(0);app.UseOriginalSound();app.NewTake();app.Challenge.StartRun();double origin=app.Challenge.Engine.Origin;int score=app.Challenge.Engine.Score,pending=app.PendingCount,played=app.Audio.Played;
    for(int t=0;t<buttons.Length;t++){yield return BloomControlVerify.Click(app,pointer,buttons[t]);Check(app.Theme==(t==0?BloomTheme.Flowers:BloomTheme.Dino) && app.Challenge.Active && app.Challenge.Engine.Origin==origin && app.Challenge.Engine.Score==score && app.RecordedCount==0 && app.PendingCount==pending && app.Audio.Played==played,"theme switch preserves active challenge, clock, score, recording and audio "+t);for(int i=0;i<7;i++)Check(app.UI.PianoKeys[i].transform.position==keys[i],"keyboard position unchanged theme "+t+" key "+i);}
    Check(app.Dino.GetComponentsInChildren<Graphic>(true).All(g=>!g.raycastTarget),"all orchard graphics and text are non-interactive observers");
    app.Challenge.Cancel();app.NewTake();app.SetGuide(false);app.TriggerNote(0);yield return new WaitForSeconds(.4f);app.SetTheme(BloomTheme.Dino);app.NewTake();heard.Clear();int eaten=app.Dino.EatenCount;played=app.Audio.MelodyPlayed;double pressed=AudioSettings.dspTime;
    yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[6]);yield return new WaitForSeconds(.02f);
    Check(app.Audio.MelodyPlayed==played+1 && heard.Count==1 && heard[0].DspTime-pressed<.1,"sound is immediate and does not wait for dinosaur travel");
    Check(app.Dino.Moving,"dinosaur is still running after the note already sounds");yield return new WaitForSeconds(.4f);
    Check(app.Dino.EatenCount==eaten+1 && Mathf.Abs(app.Dino.AvatarX-BloomData.KeyX(6))<.6f && app.RecordedCount==1 && app.Audio.MelodyPlayed==played+1,"arrival eats one apple without generating extra notes or recordings");
    app.SelectSong(0);app.NewTake();int expected=app.SelectedSong.Notes[0];eaten=app.Dino.EatenCount;int wrong=app.Dino.WrongCount;
    yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[(expected+1)%7]);yield return new WaitForSeconds(.35f);
    Check(app.Dino.WrongCount==wrong+1 && app.Dino.EatenCount==eaten && app.GuideStep==0,"wrong guided input moves but does not eat or advance");
    yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[expected]);yield return new WaitForSeconds(.4f);Check(app.GuideStep==1 && app.Dino.EatenCount==eaten+1,"correct guided retry eats once");
    app.SelectSong(0);app.NewTake();app.Challenge.StartRun();while(AudioSettings.dspTime<app.Challenge.Engine.Origin-app.Challenge.CueLeadSeconds+.1)yield return null;yield return null;Check(app.Dino.VisibleApples>0,"countdown uses upcoming chart notes rather than a new timer");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"dino-countdown.png"));
    while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.01)yield return null;
    expected=app.Challenge.Engine.Expected;eaten=app.Dino.EatenCount;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[(expected+1)%7]);yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[expected]);
    Check(app.Challenge.Engine.Wrong==1 && app.Challenge.Engine.Hits==1 && app.RecordedCount==2,"original wrong/retry scoring is retained");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"dino-catch.png"));yield return new WaitForSeconds(.4f);Check(app.Dino.EatenCount==eaten+1,"only the accepted note gets eaten");
    int misses=app.Dino.MissCount;score=app.Challenge.Engine.Score;double timeout=app.Challenge.Engine.Due+app.SelectedSong.GoodWindow+.05;
    while(AudioSettings.dspTime<timeout)yield return null;yield return null;Check(app.Dino.MissCount==misses+1 && app.Dino.EatenCount==eaten+1 && app.Challenge.Engine.Score==score,"missed apple fades without a second penalty or reward");
    app.NewTake();app.SelectSong(4);app.StartDemo();yield return new WaitForSeconds(.6f);Check(app.Dino.VisibleApples>0,"demo reads existing queued audio schedule");ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Dino-Orchard.png"));yield return new WaitForSeconds(.2f);
    yield return BloomControlVerify.Click(app,pointer,app.UI.FlowerThemeButton);Check(app.Demo && app.Dino.LabelsHidden,"switching away hides orchard without stopping demonstration");yield return BloomControlVerify.Click(app,pointer,app.UI.DinoThemeButton);Check(app.Demo && app.RecordedCount==0,"switching back does not record or restart demonstration");app.StopPlayback();
    app.NewTake();app.SetGuide(false);foreach(int key in new[]{0,6,1}){app.TriggerNote(key);yield return new WaitForSeconds(.22f);}yield return new WaitForSeconds(.1f);
    var recorded=app.RecordedNotes.ToArray();Check(recorded.Length==3,"reference performance recorded once");
    for(int t=0;t<buttons.Length;t++){
     yield return BloomControlVerify.Click(app,pointer,buttons[t]);heard.Clear();var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();capture.Begin();
     yield return BloomControlVerify.Click(app,pointer,app.UI.ReplayButton);double deadline=AudioSettings.dspTime+5;while(app.Replay && AudioSettings.dspTime<deadline)yield return null;
     Check(heard.Count==3 && app.RecordedCount==3 && !app.Replay,"theme "+t+" replays exactly the original three notes");
     for(int i=0;i<3;i++){var a=recorded[i];var b=heard[i];Check(a.Note==b.Note && a.Settings.MelodyPitch==b.Settings.MelodyPitch && a.Settings.Instrument==b.Settings.Instrument && a.Settings.Mixed==b.Settings.Mixed && a.Settings.MixLevels==b.Settings.MixLevels && a.Settings.Harmony==b.Settings.Harmony && a.Settings.Reverb==b.Settings.Reverb && a.Settings.NoteSeconds==b.Settings.NoteSeconds,"captured sound settings identical theme "+t+" note "+i);Check(Math.Abs((b.DspTime-heard[0].DspTime)-(a.Offset-recorded[0].Offset))<.04,"captured timing identical theme "+t+" note "+i);}
     capture.Save(Path.Combine(folder,"Audio","DinoTheme","theme-"+t+"-replay.wav"));UnityEngine.Object.Destroy(capture);
    }
    for(int t=0;t<buttons.Length;t++)for(int mode=0;mode<2;mode++){
     app.NewTake();yield return BloomControlVerify.Click(app,pointer,buttons[t]);app.SelectSong(0);app.Challenge.StartRun();var chart=app.Challenge.Chart;var e=app.Challenge.Engine;
     for(int i=0;i<chart.Song.Notes.Length;i++)app.Challenge.Submit(chart.Song.Notes[i],e.Origin+chart.Onsets[i]+(mode==0?0:.4),false);
     Check(e.Result.Score==(mode==0?100:60) && e.Result.Good==(mode==0?0:chart.Song.Notes.Length),"identical 100-point scoring in theme "+t+" mode "+mode);app.Challenge.Cancel();
    }
    app.NewTake();app.SelectSong(0);app.SetTheme(BloomTheme.Dino);app.UseOriginalSound();eaten=app.Dino.EatenCount;
    yield return BloomControlVerify.Click(app,pointer,app.UI.StartRunButton);
    for(int i=0;i<app.SelectedSong.Notes.Length;i++){double due=app.Challenge.Engine.Origin+app.Challenge.Chart.Onsets[i];while(AudioSettings.dspTime<due)yield return null;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[app.SelectedSong.Notes[i]]);}
    yield return new WaitForSeconds(.4f);Check(app.Challenge.ResultsVisible && app.Challenge.Engine.Result.Score==100 && app.RecordedCount==13 && app.Dino.EatenCount==eaten+13,"complete real pointer-driven level earns 100 and eats exactly 13 apples");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Dino-Result.png"));yield return new WaitForSeconds(.1f);
    app.NewTake();app.SelectSong(4);app.SetTheme(BloomTheme.Dino);app.UseOriginalSound();app.StartDemo();yield return new WaitForSeconds(.4f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Dino-Orchard.png"));yield return new WaitForSeconds(.2f);app.StopPlayback();
    Debug.Log("BLOOM_DINO_PASS two visuals / unchanged music, input, scoring and keyboard / chart-timed apples / wrong and miss / immediate audio / replay equivalence / nonblocking graphics");
   }finally{app.NoteSounded-=listen;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
