using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
 public static class BloomFiveLevelVerify {
  static void Check(bool ok,string text){if(!ok)throw new Exception("BLOOM_FIVE_FAIL "+text);Debug.Log("BLOOM_FIVE_CHECK "+text);}
  [Serializable] sealed class ExpectedSong {public string id;public int[] pitches;}
  [Serializable] sealed class Expectations {public ExpectedSong[] songs;}
  public static void Rules(){
   BloomScoringVerify.Rules();BloomTempoVerify.Rules();
   var expected=JsonUtility.FromJson<Expectations>(Resources.Load<TextAsset>("Scores/expected").text).songs;
   Check(BloomSongs.All.Length==5,"exactly five songs, no old or extra imported songs");Check(string.Join(",",BloomInstruments.Names)=="Piano,Guitar,Kantele" && Enum.GetValues(typeof(BloomInstrument)).Length==3,"exactly three instruments");
   var previous=(BloomChart)null;
   for(int i=0;i<5;i++){
    var song=BloomSongs.All[i];Check(song.Level==i+1 && BloomCatalog.MainRank(song)==i+1,"one song for each ordered level "+(i+1));
    Check(song.Available && song.Id==expected[i].id && song.Semitones.SequenceEqual(expected[i].pitches),"all built-in melody pitches match independently parsed source L"+(i+1));var chart=new BloomChart(song,new BloomAirProfile());
    Check(chart.Duration>=20 && chart.Duration<=45 && song.Notes.Length==expected[i].pitches.Length,"single representative theme within 20-45 seconds L"+(i+1));
    Debug.Log("BLOOM_LEVEL L"+song.Level+" "+song.Id+" notes="+song.Notes.Length+" zones="+chart.ZoneCount+" seconds="+chart.Duration.ToString("F2")+" notes/min="+(60/chart.MeanInterval).ToString("F2")+" mean="+chart.MeanInterval.ToString("F3"));
    if(previous!=null){Check(chart.Duration>previous.Duration,"longer run L"+song.Level);Check(chart.MeanInterval<previous.MeanInterval,"faster average input L"+song.Level);Check(song.GoodWindow<previous.Song.GoodWindow,"stricter timing L"+song.Level);}
    for(int n=1;n<song.Notes.Length;n++)Check(chart.Onsets[n]-chart.Onsets[n-1]+.0001>=new BloomAirProfile().RequiredSeconds(song.Notes[n-1],song.Notes[n],song.Level),"sensor movement budget L"+song.Level+" #"+n);
    var engine=new BloomChallengeEngine();engine.Start(chart,0);for(int n=0;n<song.Notes.Length;n++)engine.Submit(song.Notes[n],engine.Origin+chart.Onsets[n]);Check(engine.Result!=null && engine.Result.Completed && engine.Result.Score==100,"full chart can finish perfectly L"+song.Level);
    previous=chart;
   }
  }
  public static IEnumerator Run(BloomApp app,string folder){
   Rules();var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   var voices=new List<(BloomInstrument Instrument,float Gain)>();Action<int,bool,double,float,float,bool> hear=(pitch,tuning,at,gain,duration,harmony)=>{if(!harmony)voices.Add((app.Audio.LastInstrument,gain));};app.Audio.VoiceScheduled+=hear;
   try{
    Check(app.UI.InstrumentOptions.Length==3 && app.UI.MixSliders.Length==3 && app.UI.LevelButtons.Length==5 && app.UI.CategoryButtons.Length==0,"three sound rows and five level rows only");
    yield return BloomControlVerify.Click(app,pointer,app.UI.BrowseSongsButton);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"five-levels.png"));yield return new WaitForSeconds(.1f);
    for(int i=0;i<5;i++){
     if(!app.UI.LibraryVisible)yield return BloomControlVerify.Click(app,pointer,app.UI.BrowseSongsButton);
     yield return BloomControlVerify.Click(app,pointer,app.UI.LevelButtons[i]);Check(app.SelectedSongIndex==i && !app.UI.LibraryVisible,"pointer selects level "+(i+1));
    }
    yield return BloomControlVerify.Click(app,pointer,app.UI.InstrumentButton);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"three-instruments.png"));yield return new WaitForSeconds(.1f);
    for(int i=0;i<3;i++){
     yield return BloomControlVerify.Click(app,pointer,app.UI.InstrumentOptions[i]);Check((int)app.Instrument==i && !app.Mixed && !app.Harmony && app.Reverb==0,"dry solo selected by pointer "+BloomInstruments.Names[i]);
     app.NewTake();app.Guide=false;voices.Clear();app.TriggerNote(0);var data=new float[8192];float peak=0;for(int attempt=0;attempt<12;attempt++){yield return new WaitForSeconds(.06f);AudioListener.GetOutputData(data,0);peak=Mathf.Max(peak,data.Max(x=>Mathf.Abs(x)));if(peak>.001f)break;}Debug.Log("BLOOM_AUDIO_PROBE "+BloomInstruments.Names[i]+" peak="+peak+" "+app.Audio.Diagnostics());Check(peak>.001f && peak<.99f,"real audible unclipped "+BloomInstruments.Names[i]);Check(voices.Count==1 && (int)voices[0].Instrument==i,"one original voice "+i);
    }
    yield return BloomControlVerify.Click(app,pointer,app.UI.MixSoundButton);for(int i=0;i<3;i++)yield return BloomControlVerify.Drag(app,pointer,app.UI.MixSliders[i],.65f);
    app.NewTake();app.Guide=false;voices.Clear();app.TriggerNote(0);yield return new WaitForSeconds(.15f);Check(voices.Count==3 && voices.Select(v=>v.Instrument).Distinct().Count()==3 && Math.Abs(voices.Sum(v=>v.Gain)-.88)<.001,"three-layer mix normalized and no hidden violin");
    app.SetMixLevel(1,0);voices.Clear();app.TriggerNote(2);yield return new WaitForSeconds(.1f);Check(voices.Count==2 && voices.All(v=>v.Instrument!=BloomInstrument.Guitar),"guitar mute removes actual voice");
    var saved=app.MixLevels;app.NewTake();app.Guide=false;app.TriggerNote(0);yield return new WaitForSeconds(.15f);app.SetInstrument(BloomInstrument.Piano);app.UseOriginalSound();voices.Clear();app.StartReplay();yield return new WaitForSeconds(.3f);Check(app.Mixed && (app.MixLevels-saved).sqrMagnitude<.0001 && voices.Count==2,"replay restores three-instrument mix settings");app.StopPlayback();
    app.UI.DismissMenus();app.UseOriginalSound();
    for(int i=0;i<5;i++){
     app.SelectSong(i);var heard=new List<BloomApp.SoundedNote>();Action<BloomApp.SoundedNote> collect=heard.Add;app.NoteSounded+=collect;app.StartDemo();
     double limit=AudioSettings.dspTime+12;while(heard.Count<3 && AudioSettings.dspTime<limit)yield return null;
     app.NoteSounded-=collect;Check(heard.Count>=3,"audible three-note demo L"+(i+1));for(int n=0;n<3;n++)Check(heard[n].Settings.MelodyPitch==app.SelectedSong.Semitones[n],"demo preserves pitch L"+(i+1)+" #"+n);app.StopPlayback();
    }
    app.SelectSong(0);app.SetInstrument(BloomInstrument.Piano);app.UseOriginalSound();app.NewTake();Debug.Log("BLOOM_FIVE_PASS five levels, progression, hardware budgets, scores, pointer selection, three real instruments, mix/mute/replay, actual demos");
   }finally{app.Audio.VoiceScheduled-=hear;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
