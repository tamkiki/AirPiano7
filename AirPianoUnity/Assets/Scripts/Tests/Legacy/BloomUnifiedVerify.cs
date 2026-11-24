using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DesertBloom
{
    public static class BloomUnifiedVerify
    {
        public static void Rules() {
            var f=new BloomFeedback();
            for(int i=0;i<7;i++)Require(f.State(i,-1,1)==BloomKeyState.Idle,"idle key is neutral "+i,false);
            f.Apply(BloomJudgment.Wrong,6,2,10);f.Apply(BloomJudgment.Perfect,2,2,10.1);
            Require(f.State(6,1,10.2)==BloomKeyState.Idle && f.State(2,1,10.2)==BloomKeyState.Correct && f.State(1,1,10.2)==BloomKeyState.Idle,"latest verdict replaces previous verdict and temporarily hides target");
            Require(f.State(2,2,10.2)==BloomKeyState.Correct && f.State(2,2,10.5)==BloomKeyState.Target,"repeated target acknowledges green then returns to yellow");
            f.Apply(BloomJudgment.Miss,-1,4,12);Require(f.State(4,2,12.1)==BloomKeyState.Miss && f.State(4,-1,13.2)==BloomKeyState.Idle,"miss state clears after its readable feedback interval");
            double[] durations={54,41.6,72,64,70.4};
            for(int i=0;i<5;i++)Require(Math.Abs(new BloomChart(BloomSongs.All[i],new BloomAirProfile()).Duration-durations[i])<.0001,"song duration is unchanged "+(i+1));
            Require(BloomHarmony.Root(0,7)!=BloomHarmony.Root(0,0) && !BloomHarmony.Attack(0,1) && BloomHarmony.Attack(0,7),"Mary accompaniment follows phrase changes, not every note");
            Debug.Log("BLOOM_UNIFIED_RULES_PASS neutral keyboard, persistent verdicts, repeat cues, fixed durations, phrase accompaniment");
        }
        public static IEnumerator Run(BloomApp app,string folder) {
            Rules();Require(app.Audio.PianoSampleCount==9,"nine recorded acoustic piano samples are loaded");
            Require(Mathf.Abs(BloomData.Frequency(9)-440)<.001f && BloomData.Frequency(0,true)==BloomData.Frequency(0,false),"single standard tuning A4=440 Hz");
            foreach(var button in app.UI.GetComponentsInChildren<UnityEngine.UI.Button>(true))Require(button.name!="432" && button.name!="528","old tuning selectors are absent",false);
            app.NewTake();app.Guide=false;yield return null;
            for(int i=0;i<7;i++)Require(app.UI.KeyState(i)==BloomKeyState.Idle,"all seven unprompted keys are gray "+i,false);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"unified-gray.png"));yield return new WaitForSeconds(.05f);
            app.SelectSong(0);app.Guide=true;yield return null;
            Require(app.UI.KeyState(2)==BloomKeyState.Target,"expected E key is yellow");
            app.TriggerNote(6);yield return new WaitForSeconds(.08f);
            Require(app.UI.KeyState(6)==BloomKeyState.Wrong && app.UI.KeyState(2)==BloomKeyState.Idle && !app.UI.VerdictVisible,"wrong key is red alone without banner or competing target");
            Require(app.Glow[6]<.01f,"wrong note does not reward its flower");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"unified-wrong.png"));yield return new WaitForSeconds(.05f);
            app.TriggerNote(2);yield return new WaitForSeconds(.06f);
            Require(app.UI.KeyState(2)==BloomKeyState.Correct && app.UI.KeyState(6)==BloomKeyState.Idle && app.UI.KeyState(1)==BloomKeyState.Idle,"correct key alone replaces previous wrong and pauses next target");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"unified-correct.png"));yield return new WaitForSeconds(.05f);
            app.ReceiveJudgment(BloomJudgment.Miss,-1,4,AudioSettings.dspTime);yield return null;
            Require(app.UI.KeyState(4)==BloomKeyState.Miss && !app.UI.VerdictVisible,"missed note uses only its dim key and symbol");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"unified-miss.png"));yield return new WaitForSeconds(.1f);

            yield return new WaitForSeconds(.4f);
            Require(app.UI.KeyState(4)==BloomKeyState.Idle && app.UI.KeyState(1)==BloomKeyState.Target,"only next target appears after feedback interval without blocking input");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"feedback-next.png"));yield return new WaitForSeconds(.05f);
            if(Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-bloomFeedbackOnly")){Debug.Log("BLOOM_FEEDBACK_PASS sequential verdict and target, no banner, immediate retry");yield break;}
            var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();
            var signatures=new HashSet<string>();var reference=new List<int>();
            for(int pass=0;pass<6;pass++) {
                int song=pass==0?0:pass-1;bool harmony=pass!=0;
                app.NewTake();app.SelectSong(song);app.Harmony=harmony;
                var actual=new List<int>();Action<BloomApp.SoundedNote> heard=n=>{if(n.Source==BloomApp.NoteSource.Demo)actual.Add(n.Note);};
                app.NoteSounded+=heard;
                capture.Begin();var output=new float[8192];AudioListener.GetOutputData(output,0);
                app.StartDemo();int measured=0;double deadline=AudioSettings.dspTime+app.Challenge.Chart.Onsets[3]+4;
                try {
                    while(measured<4 && AudioSettings.dspTime<deadline) {
                        if(actual.Count<=measured){yield return null;continue;}
                        yield return new WaitForSeconds(.20f);
                        AudioListener.GetOutputData(output,0);
                        int expected=BloomSongs.All[song].Notes[measured],detected=Identify(output,AudioSettings.outputSampleRate,app.Preset528);
                        Require(detected==expected,"actual audio pitch L"+(song+1)+" note "+(measured+1)+" / harmony "+harmony+" detected "+detected+" expected "+expected);
                        if(measured==0){for(int i=0;i<7;i++)if(i!=expected)Require(app.Glow[i]<.01f,"accompaniment never lights another flower "+i,false);}
                        measured++;
                    }
                    Require(measured==4,"all four intro notes were heard "+song);
                    var notes=actual.GetRange(0,4);string signature=string.Join(",",notes);
                    if(!harmony)reference=notes;
                    else {Require(signatures.Add(signature),"each of the five song intros is distinct "+(song+1));if(song==0)Require(string.Join(",",reference)==signature,"harmony preserves the dry melody");}
                    string name="level-"+(song+1)+(harmony?"-harmony":"-melody")+".wav";
                    Require(capture.Save(Path.Combine(folder,"Audio",name))>48000,"actual output mix was captured / "+name);
                } finally {app.NoteSounded-=heard;app.StopPlayback();}
            }
            app.NewTake();app.SelectSong(0);app.Guide=true;app.Harmony=true;
            Debug.Log("BLOOM_UNIFIED_PASS gray/yellow/green/red/miss UI, lasting feedback, distinct sampled-piano melodies, measured pitch with harmony, unchanged durations");
        }
        internal static int Identify(float[] samples,int rate,bool tuning) {
            double best=-1;int note=-1;
            for(int i=0;i<7;i++) {
                double f=BloomData.Frequency(BloomData.Intervals[BloomSongs.MajorScale][i],tuning),score=0;
                for(int h=1;h<=3;h++) {
                    double re=0,im=0,w=2*Math.PI*f*h/rate;
                    for(int j=0;j<samples.Length;j++){double value=samples[j]*(.5-.5*Math.Cos(2*Math.PI*j/(samples.Length-1)));re+=value*Math.Cos(w*j);im+=value*Math.Sin(w*j);}
                    score+=Math.Sqrt(re*re+im*im)/(h*h);
                }
                if(score>best){best=score;note=i;}
            }
            return best>.001?note:-1;
        }
        static void Require(bool ok,string message,bool log=true){if(!ok){Debug.LogError("BLOOM_UNIFIED_FAIL "+message);if(Application.isPlaying)Application.Quit(2);throw new Exception(message);}if(log)Debug.Log("BLOOM_UNIFIED_CHECK "+message);}
    }
}
