using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace DesertBloom {
 public static class BloomAllControlsVerify {
  static void Check(bool ok,string text){if(!ok)throw new Exception("BLOOM_ALL_CONTROLS_FAIL "+text);Debug.Log("BLOOM_ALL_CONTROLS_CHECK "+text);}
  static string PathOf(Component c){string p=c.name;for(var t=c.transform.parent;t!=null;t=t.parent)p=t.name+"/"+p;return p;}
  static Button Find(BloomApp app,string name,string parent=null)=>app.UI.GetComponentsInChildren<Button>(true).Single(b=>b.name==name && (parent==null || b.transform.parent.name==parent));
  public static IEnumerator Run(BloomApp app,string folder){
   if(BloomNativeMouse.Enabled){File.WriteAllText(System.IO.Path.Combine(folder,"mouse-ready.txt"),"ready");yield return new WaitForSeconds(.7f);}
   BloomScoringVerify.Rules();var covered=new HashSet<string>();var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   Func<Button,IEnumerator> click=b=>Hit(app,pointer,b,covered);
   try {
    app.UI.DismissMenus();app.NewTake();app.SetGuide(false);app.UseOriginalSound();
    Check(!app.UI.ReplayButton.interactable,"empty recording disables replay intentionally");
    for(int i=0;i<7;i++){int n=app.RecordedCount;yield return click(app.UI.PianoKeys[i]);Check(app.RecordedCount==n+1,"free key "+(i+1)+" records exactly once / delta="+(app.RecordedCount-n)+" focused="+Application.isFocused);}
    int saved=app.RecordedCount;yield return click(Find(app,"Reset / R"));Check(app.RecordedCount==saved && app.PendingCount==0 && !app.Replay,"Reset stops audio and preserves recording");
    yield return click(Find(app,"New take"));Check(app.RecordedCount==0 && app.PendingCount==0,"New take clears recording");
    yield return click(app.UI.DemoButton);Check(app.Demo && app.RecordedCount==0,"Demo starts without recording itself");yield return click(app.UI.DemoButton);Check(!app.Replay && app.PendingCount==0,"Stop demo cancels queued notes");
    app.SetGuide(false);yield return click(app.UI.PianoKeys[0]);yield return new WaitForSeconds(.45f);yield return click(app.UI.PianoKeys[1]);
    yield return click(app.UI.ReplayButton);Check(app.TakeReplay,"recorded replay starts");yield return click(app.UI.ReplayButton);Check(!app.Replay,"Stop replay responds");
    Check(!app.Harmony && !app.UI.GetComponentsInChildren<Button>(true).Any(b=>b.name=="Harmony"),"Harmony is permanently off with no selector");
    var top=app.UI.GetComponentsInChildren<RectTransform>(true).Single(t=>t.name=="Performance controls");Check(new HashSet<string>(top.GetComponentsInChildren<Button>(true).Select(b=>b.name)).SetEquals(new[]{"Sound","Guide","Reset / R","Demo / P"}) && top.GetComponentsInChildren<TMPro.TMP_Text>(true).Length==4 && top.GetComponentsInChildren<Slider>(true).Length==0,"performance panel contains only Sound, Guide, Reset and Demo");
    yield return click(app.UI.GuideButton);Check(app.Guide && app.Scale==BloomSongs.MajorScale,"Guide enables correct song scale");yield return click(app.UI.GuideButton);Check(!app.Guide,"Guide disables");
    Check(app.UI.FlowerThemeButton.transform.parent.GetComponentsInChildren<Button>(true).Length==2,"background menu contains exactly two choices");yield return click(app.UI.DinoThemeButton);Check(app.DinoTheme && app.Theme==BloomTheme.Dino,"dino background selects");yield return click(app.UI.FlowerThemeButton);Check(app.Theme==BloomTheme.Flowers,"flower background selects");
    var speeds=new HashSet<float>();for(int i=0;i<BloomChallenge.Speeds.Length;i++){yield return click(app.UI.SpeedButton);speeds.Add(app.Challenge.Speed);}Check(speeds.Count==5 && app.Challenge.Speed==1,"all five speed choices cycle back to normal");
    var offset=Find(app,"Air timing offset");float previous=app.Challenge.arduinoOffsetSeconds;var values=new HashSet<int>();for(int i=0;i<5;i++){yield return click(offset);values.Add(Mathf.RoundToInt(app.Challenge.arduinoOffsetSeconds*1000));}Check(values.Count==5 && Math.Abs(previous-app.Challenge.arduinoOffsetSeconds)<.001,"all five offset choices cycle");
    yield return click(app.UI.PortsButton);Check(app.UI.KeyboardCaptured,"COM list opens");var portPanel=app.UI.GetComponentsInChildren<RectTransform>(true).Single(t=>t.name=="COM port list");var ports=portPanel.GetComponentsInChildren<Button>();
    if(ports.Length>0){string selected=ports[0].name;yield return click(ports[0]);Check(app.UI.PortInput.text==selected,"available COM option selects");}else{Check(portPanel.gameObject.activeSelf,"no COM devices message is visible");yield return click(app.UI.PortsButton);}
    yield return BloomControlVerify.Click(app,pointer,app.UI.PortInput);Check(app.UI.EditingPort,"COM field focuses");app.UI.PortInput.text="COM9999";
    yield return click(app.UI.ConnectButton);yield return new WaitForSeconds(.45f);Check(app.Serial.Running && app.Serial.Status.StartsWith("Arduino:"),"missing COM reports an error without blocking buttons");yield return click(app.UI.ConnectButton);Check(!app.Serial.Running,"Disconnect stops retry thread");app.UI.PortInput.text="";app.UI.DismissMenus();
    for(int i=0;i<5;i++){yield return click(app.UI.BrowseSongsButton);Check(app.UI.LibraryVisible,"library opens");yield return click(app.UI.LevelButtons[i]);Check(app.SelectedSongIndex==i && app.Guide && !app.UI.LibraryVisible,"song row selects level "+(i+1));}
    yield return click(app.UI.BrowseSongsButton);int notes=app.RecordedCount;bool guided=app.Guide;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[0]);yield return BloomControlVerify.Click(app,pointer,app.UI.GuideButton);Check(app.RecordedCount==notes && app.Guide==guided,"song modal blocks underlying piano and controls");yield return click(Find(app,"Close","Library dialog"));Check(!app.UI.LibraryVisible,"library Close works");
    yield return click(app.UI.InstrumentButton);Check(app.UI.SoundMenuVisible,"Sound opens");
    for(int i=0;i<3;i++){yield return click(app.UI.InstrumentOptions[i]);Check((int)app.Instrument==i && !app.Mixed && !app.Harmony && app.Reverb==0,"solo selects dry "+BloomInstruments.Names[i]);}
    yield return click(app.UI.MixSoundButton);for(int i=0;i<3;i++){yield return BloomControlVerify.Drag(app,pointer,app.UI.MixSliders[i],.8f);Check(app.Mixed && app.MixLevels[i]>.75f,"mix slider "+i);yield return click(app.UI.MixMuteButtons[i]);Check(app.MixLevels[i]==0,"mute layer "+i);yield return click(app.UI.MixMuteButtons[i]);Check(app.MixLevels[i]>.5f,"restore layer "+i);}
    for(int i=0;i<3;i++)yield return click(app.UI.MixMuteButtons[i]);app.NewTake();app.Guide=false;int played=app.Audio.Played;app.TriggerNote(0);yield return new WaitForSeconds(.15f);Check(app.Audio.Played==played,"muting all layers produces no voice");
    for(int i=0;i<3;i++)yield return click(app.UI.MixMuteButtons[i]);app.SetHarmony(true);app.SetReverb(.8f);yield return click(app.UI.OriginalSoundButton);Check(!app.Mixed && !app.Harmony && app.Reverb==0,"Original resets effects and mixing");
    int beforePreview=app.RecordedCount,step=app.GuideStep,melody=app.Audio.MelodyPlayed;yield return click(app.UI.AuditionButton);yield return new WaitForSeconds(1.8f);Check(app.Audio.MelodyPlayed==melody+4 && app.RecordedCount==beforePreview && app.GuideStep==step,"Preview plays four notes without changing score or recording");
    notes=app.RecordedCount;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[0]);Check(app.RecordedCount==notes,"sound modal blocks piano click-through");yield return click(app.UI.SoundCloseButton);Check(!app.UI.SoundMenuVisible && !app.UI.KeyboardCaptured,"Done releases sound modal");
    app.SelectSong(0);yield return click(app.UI.StartRunButton);Check(app.Challenge.Active && app.Challenge.Engine.State==BloomRunState.Countdown,"Start begins countdown");float locked=app.Challenge.arduinoOffsetSeconds;Check(!offset.interactable,"offset intentionally disabled during run");yield return BloomControlVerify.Click(app,pointer,offset);Check(app.Challenge.arduinoOffsetSeconds==locked,"disabled offset does not mutate run timing");
    while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.01)yield return null;
    int target=app.Challenge.Engine.Expected;yield return click(app.UI.PianoKeys[(target+1)%7]);Check(app.Challenge.Engine.Wrong==1 && app.Challenge.Engine.Index==0,"wrong pointer input penalizes without consuming target / wrong="+app.Challenge.Engine.Wrong+" index="+app.Challenge.Engine.Index+" misses="+app.Challenge.Engine.Misses+" focused="+Application.isFocused+" recorded="+app.RecordedCount);yield return click(app.UI.PianoKeys[target]);Check(app.Challenge.Engine.Hits==1 && app.RecordedCount==2,"correct retry records and scores once");
    yield return click(app.UI.StartRunButton);Check(app.Challenge.ResultsVisible && !app.Challenge.Engine.Result.Completed && app.Challenge.Engine.Result.Stars==0,"End run shows incomplete result without stars");
    notes=app.RecordedCount;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[0]);Check(app.RecordedCount==notes,"result modal blocks piano click-through");yield return click(Find(app,"Replay my run"));Check(app.TakeReplay && !app.Challenge.ResultsVisible,"Replay my run replays recorded wrong and correct notes");yield return click(app.UI.ReplayButton);Check(!app.Replay,"stop result replay");
    yield return click(app.UI.StartRunButton);yield return click(app.UI.StartRunButton);yield return click(Find(app,"Try again"));Check(app.Challenge.Active && !app.Challenge.ResultsVisible,"Try again starts fresh countdown");
    yield return click(app.UI.StartRunButton);int oldSong=app.SelectedSongIndex;yield return click(Find(app,"Next song"));Check(app.SelectedSongIndex==BloomCatalog.NextSong(oldSong) && app.Challenge.Active,"Next song selects correct level and starts countdown");
    yield return click(app.UI.StartRunButton);yield return click(app.UI.ResultSongsButton);Check(app.UI.LibraryVisible && !app.Challenge.ResultsVisible,"Choose song opens selection from results");yield return click(app.UI.LevelButtons[0]);
    yield return click(app.UI.StartRunButton);yield return click(app.UI.StartRunButton);yield return click(app.UI.ResultCloseButton);Check(!app.Challenge.ResultsVisible,"result Close works");
    yield return click(app.UI.StartRunButton);yield return click(app.UI.InstrumentButton);Check(!app.Challenge.Active && app.UI.SoundMenuVisible,"Sound remains usable during countdown and cancels run");yield return click(app.UI.SoundCloseButton);
    yield return click(app.UI.StartRunButton);yield return click(app.UI.BrowseSongsButton);Check(!app.Challenge.Active && app.UI.LibraryVisible,"Browse remains usable during countdown and cancels run");yield return click(app.UI.LevelButtons[0]);
    yield return click(app.UI.StartRunButton);yield return click(app.UI.DemoButton);Check(app.Demo && !app.Challenge.Active,"Demo exits run and starts correct song");yield return click(app.UI.DemoButton);
    var missing=app.UI.GetComponentsInChildren<Button>(true).Where(b=>!covered.Contains(PathOf(b)) && !b.transform.IsChildOf(portPanel)).Select(PathOf).ToArray();Check(missing.Length==0,"every static button received a valid pointer click; missing="+string.Join(" | ",missing));
    File.WriteAllLines(System.IO.Path.Combine(folder,"all-controls-coverage.txt"),covered.OrderBy(x=>x));app.NewTake();app.SelectSong(0);app.SetInstrument(BloomInstrument.Piano);app.UseOriginalSound();
    ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder,"FourControlsPanel.png"));yield return new WaitForSeconds(.1f);
    Debug.Log("BLOOM_ALL_CONTROLS_PASS "+covered.Count+" button paths / sliders / score100 / modals / modes / preview / replay / results / serial status");
   }finally{module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
  static IEnumerator Hit(BloomApp app,BloomPointerInput input,Button button,HashSet<string> covered){
   Check(button!=null && button.gameObject.activeInHierarchy && button.IsInteractable(),"clickable state "+(button==null?"null":PathOf(button)));
   var rect=(RectTransform)button.transform;var point=RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,rect.TransformPoint(rect.rect.center));var data=new PointerEventData(EventSystem.current){position=point};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
   Check(hits.Count>0 && hits[0].gameObject.GetComponentInParent<Button>()==button,"pointer reaches "+PathOf(button));yield return BloomControlVerify.Click(app,input,button);covered.Add(PathOf(button));
  }
 }
}
