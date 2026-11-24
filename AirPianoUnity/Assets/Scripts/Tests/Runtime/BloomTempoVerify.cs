using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
namespace DesertBloom {
 public static class BloomTempoVerify {
  static void Check(bool ok,string text){if(!ok){Application.Quit(2);throw new Exception("BLOOM_TEMPO_FAIL "+text);}Debug.Log("BLOOM_TEMPO_CHECK "+text);}
  public static void Rules(){
   foreach(var song in BloomSongs.All){var normal=new BloomChart(song,new BloomAirProfile());foreach(float speed in BloomChallenge.Speeds){var chart=new BloomChart(song,new BloomAirProfile(),speed);Check(Math.Abs(chart.Duration*speed-normal.Duration)<.000001 && chart.Song==song,"duration scales without changing notes "+song.Id+" @"+speed);for(int i=0;i<chart.Onsets.Length;i++)Check(Math.Abs(chart.Onsets[i]*speed-normal.Onsets[i])<.000001,"onset scaled "+song.Id+" #"+i+" @"+speed);}}
   Debug.Log("BLOOM_TEMPO_RULES_PASS five songs / five rates / exact shared onsets and durations");
  }
  public static IEnumerator Run(BloomApp app,string folder){
   Rules();var module=UnityEngine.EventSystems.EventSystem.current.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   var sounded=new List<BloomApp.SoundedNote>();Action<BloomApp.SoundedNote> hear=sounded.Add;app.NoteSounded+=hear;
   try {
    app.UI.DismissMenus();app.NewTake();app.SelectSong(0);app.SetTheme(BloomTheme.Dino);app.UseOriginalSound();
    var rates=new HashSet<float>();for(int i=0;i<5;i++){yield return BloomControlVerify.Click(app,pointer,app.UI.SpeedButton);rates.Add(app.Challenge.Speed);Check(Math.Abs(app.Challenge.Chart.Speed-app.Challenge.Speed)<.00001,"speed button updates chart");}Check(rates.Count==5 && app.Challenge.Speed==1,"all five rates selectable through pointer");
    app.SetGuide(false);app.TriggerNote(0);yield return new WaitForSeconds(.1f);float gate=app.RecordedNotes[0].Settings.NoteSeconds;app.NewTake();Check(app.Challenge.SetSpeed(2),"2x selected");app.SetGuide(false);app.TriggerNote(0);yield return new WaitForSeconds(.1f);Check(Math.Abs(app.RecordedNotes[0].Settings.NoteSeconds-gate)<.00001,"free-play original note length unaffected");
    app.NewTake();app.SelectSong(0);yield return BloomControlVerify.Click(app,pointer,app.UI.StartRunButton);Check(!app.UI.SpeedButton.interactable && !app.Challenge.SetSpeed(.75f) && app.Challenge.Speed==2,"speed locked while countdown or challenge runs");
    yield return null;yield return null;Check(app.Challenge.CueKey==-1 && app.Dino.HighlightedKey==-1 && app.UI.KeyState(app.Challenge.Engine.Expected)!=BloomKeyState.Target,"no keyboard cue before the corresponding apple appears");
    while(AudioSettings.dspTime<app.Challenge.Engine.Origin-app.Challenge.CueLeadSeconds+.15)yield return null;yield return null;yield return null;
    int expected=app.Challenge.Engine.Expected;Check(app.Challenge.CueKey==-1 && app.Dino.HighlightedKey==-1 && app.UI.KeyState(expected)!=BloomKeyState.Target && app.Dino.VisibleApples==1,"falling apple previews the note without a premature playable key cue");
    float startY=app.Dino.PreviewY;yield return new WaitForSeconds(.15f);Check(app.Dino.PreviewY>startY,"apple descends at selected speed");ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Tempo-Sync.png"));
    while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.01)yield return null;yield return null;Check(app.Challenge.CueKey==expected && app.Dino.HighlightedKey==expected,"apple and key become actionable together inside the scoring window");yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[expected]);yield return null;yield return null;
    Check(app.Challenge.Engine.Hits==1 && app.Dino.HighlightedKey==-1 && !Enumerable.Range(0,7).Any(i=>app.UI.KeyState(i)==BloomKeyState.Target),"verdict suppresses both next apple marker and keyboard marker together");app.NewTake();
    var tempos=new[]{1f,2f};foreach(float speed in tempos){Check(app.Challenge.SetSpeed(speed),"idle speed change allowed");app.SelectSong(0);sounded.Clear();app.StartDemo();yield return null;Check(!app.UI.SpeedButton.interactable && !app.Challenge.SetSpeed(.75f),"demo locks speed");double end=AudioSettings.dspTime+8;while(sounded.Count<3 && AudioSettings.dspTime<end)yield return null;Check(sounded.Count>=3,"demo produces first three notes @"+speed);for(int i=0;i<3;i++){Check(sounded[i].Settings.MelodyPitch==app.SelectedSong.Semitones[i],"speed preserves melody pitch @"+speed);if(i>0)Check(Math.Abs((sounded[i].DspTime-sounded[0].DspTime)-(app.Challenge.Chart.Onsets[i]-app.Challenge.Chart.Onsets[0]))<.04,"demo follows selected chart tempo @"+speed);}app.StopPlayback();}
    app.NewTake();app.SelectSong(0);Check(app.Challenge.SetSpeed(2),"fast challenge configured");int eaten=app.Dino.EatenCount;yield return BloomControlVerify.Click(app,pointer,app.UI.StartRunButton);
    for(int i=0;i<app.SelectedSong.Notes.Length;i++){double due=app.Challenge.Engine.Origin+app.Challenge.Chart.Onsets[i];while(AudioSettings.dspTime<due)yield return null;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[app.SelectedSong.Notes[i]]);}
    yield return new WaitForSeconds(.4f);Check(app.Challenge.Engine.Result.Score==100 && app.RecordedCount==13 && app.Dino.EatenCount==eaten+13,"2x complete game: 13 inputs, 13 eaten apples, 100 points");ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Tempo-Result.png"));app.Challenge.Cancel();
    var records=app.RecordedNotes.ToArray();Check(app.Challenge.SetSpeed(.75f),"speed can change after completion");sounded.Clear();app.StartReplay();double stop=AudioSettings.dspTime+20;while(app.Replay && AudioSettings.dspTime<stop)yield return null;Check(sounded.Count==records.Length && !app.Replay,"recorded take replays all notes after speed selection changed");for(int i=1;i<sounded.Count;i++)Check(Math.Abs((sounded[i].DspTime-sounded[0].DspTime)-(records[i].Offset-records[0].Offset))<.04,"recorded timing preserved #"+i);
    app.NewTake();app.SelectSong(4);app.Challenge.SetSpeed(1.5f);app.SetTheme(BloomTheme.Dino);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Tempo-Settings.png"));yield return new WaitForSeconds(.2f);Debug.Log("BLOOM_TEMPO_PASS synchronized apple and key cues / 5 rates / no pitch shift / locks / 2x game / original take timing");
   }finally{app.NoteSounded-=hear;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
