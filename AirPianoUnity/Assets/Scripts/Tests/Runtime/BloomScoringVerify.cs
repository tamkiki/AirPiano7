using System;
using System.Collections;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
 public static class BloomScoringVerify {
  static void Check(bool ok,string text){if(!ok)throw new Exception("BLOOM_SCORING_FAIL "+text);Debug.Log("BLOOM_SCORING_CHECK "+text);}
  static BloomChart Chart(int count=5){return new BloomChart(new BloomSong(3,"Score fixture","",Enumerable.Range(0,count).Select(i=>i%5).ToArray(),Enumerable.Repeat(1d,count).ToArray(),2,.45,.2,id:"score-test"),new BloomAirProfile());}
  static BloomChallengeEngine Start(BloomChart c){var e=new BloomChallengeEngine();e.Start(c,0);return e;}
  static BloomRunResult Finish(int perfect,int good,int missing=0){var c=Chart(perfect+good+missing);var e=Start(c);for(int i=0;i<perfect+good;i++)e.Submit(c.Song.Notes[i],e.Origin+c.Onsets[i]+(i<perfect?0:.3));for(int i=0;i<missing;i++)e.Submit(e.Expected,e.Due+c.Song.GoodWindow+.1);return e.Result;}
  public static void Rules(){
   Check(!Enum.IsDefined(typeof(BloomJudgment),"Early"),"Early judgment removed");
   var p=Finish(5,0);Check(p.Score==100 && p.Perfect==5 && p.Stars==5 && p.Grade=="S","all Perfect = 100 and S / five stars");
   var g=Finish(0,5);Check(g.Score==60 && g.Good==5 && g.Perfect==0 && g.Stars==2 && g.Grade=="C" && Math.Abs(g.Timing-60)<.001,"all Good = 60, including rhythm metric");
   var c=Chart();var e=Start(c);e.Submit(0,e.Origin);Check(e.Submit(1,e.Origin+.01)==BloomJudgment.Travel && e.Score==20 && e.Good==0 && e.Index==1 && e.Combo==1,"correct input before its scoring window gives no score or progress");
   Check(e.Submit(1,e.Due-.3)==BloomJudgment.Good && e.Score==32 && e.Good==1,"correct early input inside the window earns Good at 60 percent");
   e=Start(c);Check(e.Submit(0,e.Origin+.1999)==BloomJudgment.Perfect,"inside Perfect boundary");
   e=Start(c);Check(e.Submit(0,e.Origin+.2001)==BloomJudgment.Good,"outside Perfect becomes Good");
   foreach(double clock in new[]{0d,100d,10000d,1000000d})foreach(double offset in new[]{0d,.25d}){
    e=new BloomChallengeEngine();e.Start(c,clock);Check(e.Submit(0,e.Origin+c.Song.PerfectWindow+offset,offset)==BloomJudgment.Perfect,"exact Perfect edge independent of clock and Arduino offset");
    e=new BloomChallengeEngine();e.Start(c,clock);Check(e.Submit(0,e.Origin+c.Song.GoodWindow+offset,offset)==BloomJudgment.Good && e.Misses==0,"exact Good edge is not lost to timeout rounding");
   }
   e=Start(c);Check(e.Submit(0,e.Origin+.4499)==BloomJudgment.Good,"correct late input before timeout is Good");
   e=Start(c);e.Tick(e.Origin+.4501);Check(e.Misses==1 && e.Score==0 && e.Index==0 && e.PendingMiss && e.Result==null,"timeout records Miss but retains the unplayed target");
   e=Start(c);e.Submit(4,e.Origin);Check(e.Wrong==1 && e.Index==0 && e.Combo==0,"wrong key does not consume target");e.Submit(0,e.Origin);Check(e.Score==16,"one five-note Perfect minus one Wrong = 16 (20 minus 4)");
   e.Submit(4,e.Due);e.Submit(1,e.Due);e.Submit(2,e.Due+.3);e.Submit(3,e.Due+.3);e.Submit(e.Expected,e.Due+.4501);
   Check(e.Result.Score==56 && e.Perfect==2 && e.Good==2 && e.Wrong==2 && e.Misses==1,"mixed run 2P + 2G + 1M - 2W = 56");
   Check(e.Combo==0 && e.MaxCombo==3 && Math.Abs(e.Result.Accuracy-400d/7)<.001 && Math.Abs(e.Result.Timing-80)<.001,"combo, accuracy and rhythm stay consistent");
   e=Start(c);e.Submit(0,e.Origin);e.Submit(4,e.Due-.3);Check(e.Wrong==0 && e.Judgment==BloomJudgment.Travel,"early wrong zones remain unpenalized travel");e.Submit(1,e.Due+.25,.25);Check(e.Perfect==2 && e.Score==40,"Arduino compensation retains Perfect timing");
   e=Start(c);e.Submit(0,e.Origin-.1);Check(e.Hits==0 && e.Score==0,"countdown does not score");
   foreach(double offset in new[]{0d,.25d}){
    e=Start(c);e.Submit(0,e.Origin);Check(e.Submit(1,e.Due-c.Song.GoodWindow+offset,offset)==BloomJudgment.Good,"inclusive early Good edge with compensated timestamps");
    e=Start(c);e.Submit(0,e.Origin);Check(e.Submit(1,e.Due-c.Song.GoodWindow-.0001+offset,offset)==BloomJudgment.Travel && e.Index==1,"outside early Good window does not consume target");
   }
   e=Start(c);for(int i=0;i<100;i++)e.Submit(i%7,e.Origin+.01+i*.001);Check(e.Hits<=1 && e.Index<=1 && e.Result==null,"rapid key sweep cannot finish a chart or farm Good hits");
   e=Start(c);for(int i=0;i<50;i++)e.Submit(4,e.Origin);for(int i=0;i<5;i++)e.Submit(c.Song.Notes[i],e.Due);Check(e.Result.Score==0,"wrong penalties clamp at zero");
   var miss=Finish(0,0,5);Check(miss.Score==0 && miss.Misses==5 && miss.Timing==0,"all Miss = zero");
   Check(Finish(9,1).Score==96 && Finish(9,1).Stars==5,"S threshold scaled to 95 with accuracy condition");Check(Finish(7,3).Score==88 && Finish(7,3).Stars==4,"A threshold scaled to 85");Check(Finish(6,4).Score==84 && Finish(6,4).Stars==3,"B threshold scaled to 70");Check(Finish(1,0,4).Stars==1,"positive low score = one star");
   e=Start(c);e.Submit(0,e.Origin);e.EndEarly();Check(!e.Result.Completed && e.Result.Stars==0 && e.Result.Misses==4,"early finish awards no stars and accounts for remaining misses");
   Debug.Log("BLOOM_SCORING_RULES_PASS 100 / Good60 / Wrong20-per-note / no Early / boundaries / timing / grades");
  }
  public static IEnumerator Run(BloomApp app,string folder){
   Rules();var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   try {
    foreach(var theme in new[]{BloomTheme.Flowers,BloomTheme.Dino}){
     app.NewTake();app.SetTheme(theme);while(app.SceneNavigation.IsLoading)yield return null;
     app.SelectSong(0);app.Challenge.StartRun();while(AudioSettings.dspTime<app.Challenge.Engine.Origin-.5)yield return null;
     yield return null;
     var firstKey=app.UI.PianoKeys[app.Challenge.Engine.Expected];
     Check(firstKey.GetComponentsInChildren<TMP_Text>().Single(t=>t.name=="Key status").text=="","countdown uses visual cue without timing text on keys");
     while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.02)yield return null;yield return null;
     Check(firstKey.GetComponentsInChildren<TMP_Text>().Single(t=>t.name=="Key status").text=="","eligible target has no timing text on keys");
     if(app.Challenge.Engine.Hits==0)app.TriggerNote(app.Challenge.Engine.Expected);
     yield return null;yield return null;
     int hits=app.Challenge.Engine.Hits,recorded=app.RecordedCount,played=app.Audio.MelodyPlayed;
     Check(hits==1 && app.Challenge.Engine.Due-AudioSettings.dspTime>app.SelectedSong.GoodWindow+.05,"next target has not reached its early scoring window");
     app.TriggerNote(app.Challenge.Engine.Expected);yield return null;yield return null;
     Check(app.Challenge.Engine.Hits==hits && app.RecordedCount==recorded && app.Audio.MelodyPlayed>played,"too-early input stays audible without score or recording in "+theme);
    }
    var fixture=new BloomSong(1,"Legacy fixture","",new[]{0},new[]{1d},2,.65,.25,id:"verify-"+Guid.NewGuid().ToString("N"));string key="DesertBloom.Song."+fixture.ScoreVersion+"."+fixture.Id+".score";
    try{PlayerPrefs.SetInt(key,10000);Check(app.Challenge.BestScore(fixture)==0,"legacy ten-thousand-point score cannot leak into new best");}finally{PlayerPrefs.DeleteKey(key);}
    for(int kind=0;kind<2;kind++){
     app.SelectSong(0);app.Challenge.StartRun();var chart=app.Challenge.Chart;var engine=app.Challenge.Engine;
     for(int i=0;i<chart.Song.Notes.Length;i++)app.Challenge.Submit(chart.Song.Notes[i],engine.Origin+chart.Onsets[i]+(kind==0?.4:0),false);
     yield return null;yield return null;
     var labels=app.UI.GetComponentsInChildren<TMP_Text>(true);string grade=labels.Single(t=>t.name=="Grade and score").text;string counts=labels.Single(t=>t.name=="Note breakdown").text;
     Check(app.UI.ResultPanelVisible && engine.Result.Score==(kind==0?60:100) && grade.Contains((kind==0?"60":"100")+" / 100") && !grade.Contains("10000"),"result panel shows correct 100-point score");Check(!counts.Contains("Early") && counts.Contains("Good "+(kind==0?chart.Song.Notes.Length:0)),"result breakdown has no Early category");
     ScreenCapture.CaptureScreenshot(Path.Combine(folder,kind==0?"score100-good.png":"score100-perfect.png"));yield return new WaitForSeconds(.1f);
     Check(app.UI.PianoKeys.All(b=>b.GetComponentsInChildren<TMP_Text>().Single(t=>t.name=="Key status").text==""),"game keys keep status text hidden on the results screen");
     yield return BloomControlVerify.Click(app,pointer,app.UI.ResultCloseButton);Check(!app.Challenge.ResultsVisible,"result Close still responds");
     Check(!app.UI.PianoKeys.SelectMany(b=>b.GetComponentsInChildren<TMP_Text>()).Any(t=>t.text=="WAIT" || t.text=="PLAY NOW"),"no WAIT or PLAY NOW reappears after returning to free mode");
    }
    app.NewTake();Debug.Log("BLOOM_SCORING_PASS actual 100-point result UI / Good only / saved-score isolation / pointer close");
   }finally{module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
