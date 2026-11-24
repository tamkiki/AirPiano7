using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
 public static class BloomDinoUXVerify {
  static void Check(bool ok,string detail){if(!ok)throw new Exception("BLOOM_DINO_UX_FAIL "+detail);Debug.Log("BLOOM_DINO_UX_CHECK "+detail);}
  static IEnumerator Until(double at){while(AudioSettings.dspTime<at)yield return null;}
  public static IEnumerator Run(BloomApp app,string folder){
   var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   try {
    app.UI.DismissMenus();app.SetTheme(BloomTheme.Dino);app.UseOriginalSound();app.NewTake();app.SetGuide(false);
    int eaten=app.Dino.EatenCount;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[6]);Check(app.Dino.ActiveFlights>0,"live catch begins before reset");
    yield return BloomControlVerify.Click(app,pointer,app.UI.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name=="New take")); // interrupted catches must never complete in the next scene
    Check(app.Dino.ActiveFlights==0,"New take removes previous flights immediately");yield return new WaitForSeconds(.6f);
    Check(app.Dino.EatenCount==eaten && app.RecordedCount==0 && Mathf.Abs(app.Dino.AvatarX-BloomData.KeyX(3))<.6f,"reset returns smoothly to center with no ghost catch or recording");
    int sounds=app.Audio.MelodyPlayed;app.SetGuide(false);eaten=app.Dino.EatenCount;float previous=app.Dino.AvatarX,maxVelocity=0;double sampledAt=AudioSettings.dspTime;
    foreach(int key in new[]{0,6,0,6,3}){yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);double until=AudioSettings.dspTime+.07;while(AudioSettings.dspTime<until){float pos=app.Dino.AvatarX;double now=AudioSettings.dspTime;if(now>sampledAt)maxVelocity=Mathf.Max(maxVelocity,(float)(Math.Abs(pos-previous)/(now-sampledAt)));Check(pos>=BloomData.KeyX(0)-1 && pos<=BloomData.KeyX(6)+1,"rapid travel stays inside keyboard lanes");previous=pos;sampledAt=now;yield return null;}}
    yield return new WaitForSeconds(.6f);Check(app.Dino.EatenCount==eaten+5 && app.Audio.MelodyPlayed==sounds+5 && app.RecordedCount==5 && maxVelocity<14000,"rapid opposite-lane gestures: eaten="+(app.Dino.EatenCount-eaten)+" sounds="+(app.Audio.MelodyPlayed-sounds)+" recorded="+app.RecordedCount+" max px/sec="+maxVelocity);
    app.NewTake();app.SelectSong(0);double hitAt=AudioSettings.dspTime;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[app.SelectedSong.Notes[0]]);yield return Until(hitAt+.4);yield return null;
    int next=app.SelectedSong.Notes[app.GuideStep];Check(app.Dino.HighlightedKey==-1 && app.UI.KeyState(next)!=BloomKeyState.Target,"free guide waits for catch before both next cues");
    yield return Until(hitAt+.65);yield return null;yield return null;Check(app.Dino.HighlightedKey==next && app.UI.KeyState(next)==BloomKeyState.Target,"free guide restores apple and key together");
    app.NewTake();app.SelectSong(4);app.Challenge.SetSpeed(2);app.StartDemo();yield return new WaitForSeconds(.18f);eaten=app.Dino.EatenCount;Check(app.Dino.ActiveFlights>0,"demo has an in-flight apple");app.StopPlayback();yield return new WaitForSeconds(.6f);Check(!app.Replay && app.Dino.ActiveFlights==0 && app.Dino.EatenCount==eaten,"stopping demo cancels unconsumed apples");
    foreach(float rate in BloomChallenge.Speeds){
     app.NewTake();app.SelectSong(0);Check(app.Challenge.SetSpeed(rate),"rate selected "+rate);yield return BloomControlVerify.Click(app,pointer,app.UI.StartRunButton);double origin=app.Challenge.Engine.Origin,lead=app.Challenge.CueLeadSeconds;
     int warmSounds=app.Audio.MelodyPlayed,warmEaten=app.Dino.EatenCount,warmWrong=app.Dino.WrongCount;var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();capture.Begin();
     for(int k=0;k<7;k++){yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[k]);yield return null;Check(Mathf.Abs(app.Dino.TargetX-BloomData.KeyX(k))<.1f,"countdown key moves dinosaur @"+rate+" key "+k);}
     Check(app.Audio.MelodyPlayed==warmSounds+7 && app.RecordedCount==0 && app.Challenge.Engine.Index==0 && app.Challenge.Engine.Score==0 && app.Challenge.Engine.Wrong==0 && app.Dino.EatenCount==warmEaten && app.Dino.WrongCount==warmWrong,"all seven countdown keys sound without score, recording or apple consumption @"+rate);
     Check(capture.Save(Path.Combine(folder,"Audio","DinoWarmup",rate.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+"x.wav"))>0,"countdown listener audio captured @"+rate);UnityEngine.Object.Destroy(capture);
     yield return Until(origin-lead-.08);yield return null;Check(app.Dino.HighlightedKey==-1,"no premature target before cue lead @"+rate);
     yield return Until(origin-lead+.12);yield return null;yield return null;int key=app.Challenge.Engine.Expected;
     Check(app.Dino.HighlightedKey==-1 && app.UI.KeyState(key)!=BloomKeyState.Target && app.Dino.PreviewY>232 && app.Dino.PreviewY<404,"countdown preview is not a premature click instruction @"+rate);
     Check(app.Dino.VisibleApples==1,"repeated opening notes show one solid apple, no ghost previews @"+rate);
     Check(app.Dino.SceneStatus.StartsWith("READY"),"clear countdown state @"+rate);
     yield return Until(origin+.02);yield return null;yield return null;
     Check(app.Dino.HighlightedKey==key && app.UI.KeyState(key)==BloomKeyState.Target && Mathf.Abs(app.Dino.HighlightedY-404)<.1f && app.Dino.SceneStatus=="GO!","apple reaches landing ring exactly at Go @"+rate);
     if(rate==2)ScreenCapture.CaptureScreenshot(Path.Combine(folder,"DinoUX-Go.png"));
     yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);yield return null;
     Check(app.Challenge.Engine.Hits==1 && app.Dino.HighlightedKey==-1 && app.UI.KeyState(key)==BloomKeyState.Correct,"hit animation and next cue do not conflict @"+rate);
     app.NewTake();yield return new WaitForSeconds(.05f);
    }
    // An unplayed note disappears only when the existing judge actually calls Miss.
    app.SelectSong(0);app.Challenge.SetSpeed(2);app.Challenge.StartRun();yield return Until(app.Challenge.Engine.Origin+.02);int expected=app.Challenge.Engine.Expected;
    eaten=app.Dino.EatenCount;int missed=app.Dino.MissCount;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[(expected+1)%7]);
    Check(app.Challenge.Engine.Wrong==1 && app.Challenge.Engine.Index==0 && app.Dino.WrongCount>0,"wrong gesture leaves the current apple available");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"DinoUX-Wrong.png"));yield return Until(app.Challenge.Engine.Origin+app.SelectedSong.GoodWindow+.04);yield return null;yield return null;
    Check(app.Dino.MissCount==missed+1 && app.Dino.EatenCount==eaten && app.Challenge.Engine.Misses==1,"miss drops one apple with no extra consumption or score change");
    app.NewTake();app.SelectSong(0);app.Challenge.SetSpeed(2);eaten=app.Dino.EatenCount;yield return BloomControlVerify.Click(app,pointer,app.UI.StartRunButton);
    for(int i=0;i<app.SelectedSong.Notes.Length;i++){
     yield return Until(app.Challenge.Engine.Origin+app.Challenge.Chart.Onsets[i]);yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[app.SelectedSong.Notes[i]]);
     if(i==4){double origin=app.Challenge.Engine.Origin;int count=app.RecordedCount;float before=app.Dino.AvatarX;app.SetTheme(BloomTheme.Flowers);Check(app.Dino.LabelsHidden,"switching away immediately hides every apple label");app.SetTheme(BloomTheme.Dino);Check(Mathf.Abs(app.Dino.AvatarX-before)<.01f && app.Challenge.Engine.Origin==origin && app.RecordedCount==count,"background round trip preserves avatar position and challenge timeline");}
    }
    yield return null;yield return null;
    Check(app.Challenge.ResultsVisible && app.Dino.SettlingResult && !app.UI.ResultPanelVisible,"score is finalized but panel waits for last catch");
    Check(!app.UI.SpeedButton.interactable && !app.Challenge.SetSpeed(.75f) && app.Challenge.Speed==2,"result speed stays locked to completed run");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"DinoUX-Finish.png"));
    double deadline=AudioSettings.dspTime+1;while(!app.UI.ResultPanelVisible && AudioSettings.dspTime<deadline)yield return null;
    Check(app.UI.ResultPanelVisible && app.Challenge.Engine.Result.Score==100 && app.RecordedCount==13,"result appears within one second with original 100-point outcome");
    Check(app.Dino.EatenCount==eaten+13,"all thirteen catches finish exactly once, including background round trip");
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,"DinoUX-Result.png"));yield return new WaitForSeconds(.1f);
    yield return BloomControlVerify.Click(app,pointer,app.UI.ResultCloseButton);Check(!app.Challenge.ResultsVisible && !app.UI.ResultPanelVisible,"result Close returns to playable scene");
    Check(app.StartReplay(),"recorded take starts");yield return new WaitForSeconds(.18f);eaten=app.Dino.EatenCount;app.NewTake();yield return new WaitForSeconds(.6f);
    Check(!app.Replay && app.RecordedCount==0 && app.Dino.ActiveFlights==0 && app.Dino.EatenCount==eaten,"cancelled replay leaves no ghost apples or delayed rewards");
    // Dense upper-level intervals exercise repeated hand changes while the avatar is still moving.
    app.SelectSong(4);app.Challenge.SetSpeed(2);app.Challenge.StartRun();
    for(int i=0;i<8;i++){yield return Until(app.Challenge.Engine.Origin+app.Challenge.Chart.Onsets[i]);yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[app.SelectedSong.Notes[i]]);}
    yield return new WaitForSeconds(.4f);Check(app.Challenge.Engine.Hits==8 && app.Challenge.Engine.Wrong==0 && app.Challenge.Engine.Misses==0 && app.RecordedCount==8,"Level 5 at 2x follows first eight dense beats without animation blocking input");
    app.NewTake();app.SelectSong(0);app.Challenge.SetSpeed(1);Debug.Log("BLOOM_DINO_UX_PASS 5 rates / countdown landing / rapid reversals / reset-demo-replay cleanup / background continuity / finish before results / Level5 dense gestures");
   }finally{module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
