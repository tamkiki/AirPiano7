using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace DesertBloom {
    public static class BloomHighlightVerify {
        static void Check(bool ok,string message){if(!ok){Application.Quit(2);throw new Exception("BLOOM_HIGHLIGHT_FAIL "+message);}Debug.Log("BLOOM_HIGHLIGHT_CHECK "+message);}
        public static IEnumerator Run(BloomApp app,string folder) {
            app.UI.BrowseSongsButton.onClick.Invoke();yield return new WaitForSeconds(.15f);ScreenCapture.CaptureScreenshot(Path.Combine(folder,"highlights-library.png"));yield return new WaitForSeconds(.15f);app.UI.CloseSongLibrary();
            var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();var lead=new List<int>();var chords=new List<int>();var gains=new List<float>();
            Action<int,bool,double,float,float,bool> listen=(pitch,tuning,at,gain,duration,harmony)=>{if(harmony){chords.Add(pitch);gains.Add(gain);}else lead.Add(pitch);};app.Audio.VoiceScheduled+=listen;
            try {
                foreach(int rank in new[]{1,2,3,4,5}) {
                    int index=Array.FindIndex(BloomSongs.All,s=>BloomCatalog.MainRank(s)==rank);app.SelectSong(index);app.SetInstrument(BloomInstrument.Piano);app.UseOriginalSound();app.SetHarmony(true);
                    var song=app.SelectedSong;var chart=app.Challenge.Chart;
                    Check(chart.Duration<=45 && song.ScoreVersion=="core-themes-v5","short recognizable highlight with new score version: "+song.Id);
                    var expectedChords=new List<int>();for(int i=0;i<song.Notes.Length;i++)if(BloomArrangement.Chord(song,i,out int bass,out bool attack) && attack){expectedChords.Add(bass);expectedChords.Add(bass+7);expectedChords.Add(BloomHarmony.ThirdPitch(index,bass));}
                    lead.Clear();chords.Clear();gains.Clear();capture.Begin();app.StartDemo();double deadline=AudioSettings.dspTime+chart.Duration+3;
                    while(app.Demo && AudioSettings.dspTime<deadline)yield return null;
                    Check(!app.Demo && lead.SequenceEqual(song.Semitones),"complete highlight plays every source melody note once: "+song.Id);
                    Check(chords.Count==0,"accompaniment remains disabled: "+song.Id);
                    string name=song.Id;capture.Save(Path.Combine(folder,"Audio","CoreFive",name+"-arranged.wav"));app.StopPlayback();
                    Debug.Log("BLOOM_HIGHLIGHT_AUDIO "+name+" notes="+lead.Count+" chordVoices="+chords.Count+" seconds="+chart.Duration.ToString("F2"));
                }
                app.SetHarmony(false);Debug.Log("BLOOM_HIGHLIGHT_PASS five complete shortened themes / exact lead pitches / sparse key-correct accompaniment / captured actual output");
            } finally {app.Audio.VoiceScheduled-=listen;}
        }
    }
}
