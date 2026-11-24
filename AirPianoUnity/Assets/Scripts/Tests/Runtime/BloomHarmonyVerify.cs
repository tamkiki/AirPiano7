using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
 public static class BloomHarmonyVerify {
  static void Check(bool ok,string text){if(!ok)throw new Exception("BLOOM_HARMONY_OFF_FAIL "+text);Debug.Log("BLOOM_HARMONY_OFF_CHECK "+text);}
  public static IEnumerator Run(BloomApp app,string folder){
   var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
   int harmony=0,melody=0;var sounded=new List<BloomApp.SoundedNote>();Action<int,bool,double,float,float,bool> voice=(p,t,a,g,d,h)=>{if(h)harmony++;else melody++;};Action<BloomApp.SoundedNote> heard=sounded.Add;
   app.Audio.VoiceScheduled+=voice;app.NoteSounded+=heard;
   try {
    app.UI.DismissMenus();app.SetTheme(BloomTheme.Dino);app.NewTake();
    Check(!app.UI.GetComponentsInChildren<UnityEngine.UI.Button>(true).Any(b=>b.name=="Harmony"),"Harmony option removed");
    app.Harmony=true;app.SetHarmony(true);Check(!app.Harmony,"compatibility settings cannot re-enable accompaniment");
    for(int instrument=0;instrument<3;instrument++){
     app.NewTake();app.SetGuide(false);app.SetInstrument((BloomInstrument)instrument);app.SetReverb(0);int before=melody;
     foreach(int key in new[]{0,2,4}){yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);yield return new WaitForSeconds(.05f);}
     Check(melody==before+3 && harmony==0 && app.RecordedCount==3 && app.RecordedNotes.All(n=>!n.Settings.Harmony),"three original solo notes with no accompaniment: "+instrument);
    }
    app.NewTake();app.SetGuide(false);for(int i=0;i<3;i++)app.SetMixLevel(i,.7f);int lead=melody;app.TriggerNote(0);yield return new WaitForSeconds(.08f);
    Check(melody==lead+3 && harmony==0,"three-instrument mix remains available without harmony");
    // Feed a previously recorded ON take into the real replay path.
    app.NewTake();var recording=(List<BloomApp.RecordedNote>)typeof(BloomApp).GetField("recording",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(app);
    recording.Add(new BloomApp.RecordedNote{Note=0,Offset=0,Settings=new BloomApp.SoundSettings{Instrument=BloomInstrument.Piano,Harmony=true,HarmonyAttack=true,ArrangedChord=true,ChordBass=-12,CustomPitch=true,MelodyPitch=7,NoteSeconds=.6f,RewardFlower=true}});
    sounded.Clear();lead=melody;Check(app.StartReplay(),"legacy ON take starts replay");double deadline=AudioSettings.dspTime+3;while(app.Replay && AudioSettings.dspTime<deadline)yield return null;
    Check(!app.Replay && sounded.Count==1 && !sounded[0].Settings.Harmony && melody==lead+1 && harmony==0 && !app.Harmony,"old ON recording replays melody only");app.StopPlayback();
    for(int song=0;song<BloomSongs.All.Length;song++){
     app.NewTake();app.SelectSong(song);app.Challenge.SetSpeed(2);app.SetInstrument((BloomInstrument)(song%3));app.UseOriginalSound();app.SetHarmony(true);sounded.Clear();
     yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);deadline=AudioSettings.dspTime+7;while(sounded.Count<3 && AudioSettings.dspTime<deadline)yield return null;
     Check(sounded.Count>=3 && sounded.Take(3).Select(n=>n.Settings.MelodyPitch).SequenceEqual(app.SelectedSong.Semitones.Take(3)) && harmony==0 && !app.Harmony && app.RecordedCount==0,"demo retains original melody with no accompaniment: "+app.SelectedSong.Id);
     yield return BloomControlVerify.Click(app,pointer,app.UI.DemoButton);
    }
    app.NewTake();app.SelectSong(0);app.Challenge.StartRun();while(AudioSettings.dspTime<app.Challenge.Engine.Origin+.01)yield return null;
    int expected=app.Challenge.Engine.Expected;yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[(expected+1)%7]);yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[expected]);
    Check(app.Challenge.Engine.Wrong==1 && app.Challenge.Engine.Hits==1 && app.RecordedCount==2 && harmony==0,"wrong/correct game input retains scoring and recording without accompaniment");
    app.NewTake();app.SelectSong(0);app.Challenge.SetSpeed(1);app.UseOriginalSound();Debug.Log("BLOOM_HARMONY_OFF_PASS no option / always OFF / three solos and mix / legacy ON replay sanitized / five demos / unchanged scoring");
   }finally{app.Audio.VoiceScheduled-=voice;app.NoteSounded-=heard;module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
  }
 }
}
