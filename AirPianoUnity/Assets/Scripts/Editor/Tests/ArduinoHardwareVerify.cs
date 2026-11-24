using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DesertBloom.Editor {
    // Explicit opt-in real USB probe; never runs during ordinary editor startup.
    [InitializeOnLoad]
    public static class ArduinoHardwareVerify {
        const string Armed="AirPiano.HardwareProbe";
        static BloomApp app;
        static double started;
        static int notes;
        static int zones;
        static bool subscribed;
        static ArduinoHardwareVerify(){EditorApplication.update+=Tick;}
        public static void OpenConnectedForReview(){
            SessionState.SetBool("AirPiano.ConnectForReview",true);
            BloomEditorVerify.OpenForReview();
        }
        public static void OpenFreeInputForReview(){
            SessionState.SetBool("AirPiano.FreeInputReview",true);
            OpenConnectedForReview();
        }
        public static void Run(){
            SessionState.SetInt("AirPiano.HardwareProbe.Theme",(int)BloomTheme.Flowers);
            SessionState.SetBool(Armed,true);
            SessionState.SetString("AirPiano.HardwareProbe.Start",DateTime.UtcNow.ToString("O"));
            BloomEditorVerify.OpenForReview();
        }
        public static void RunDino(){
            SessionState.SetInt("AirPiano.HardwareProbe.Theme",(int)BloomTheme.Dino);
            SessionState.SetBool(Armed,true);
            BloomEditorVerify.OpenSceneForReview(BloomBuilder.DinoScene);
        }
        static void Tick(){
            if(SessionState.GetBool("AirPiano.HardwareProbe.Close",false) && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling){
                SessionState.SetBool("AirPiano.HardwareProbe.Close",false);
                EditorApplication.Exit(SessionState.GetInt("AirPiano.HardwareProbe.Exit",0));return;
            }
            if(SessionState.GetBool("AirPiano.ConnectForReview",false) && EditorApplication.isPlaying && !EditorApplication.isCompiling){
                var review=UnityEngine.Object.FindObjectOfType<BloomApp>();
                if(review!=null && review.Serial!=null){
                    if(SessionState.GetBool("AirPiano.FreeInputReview",false)){
                        review.SetGuide(false);review.UI.DismissMenus();SessionState.SetBool("AirPiano.FreeInputReview",false);
                    }
                    review.Serial.Connect();SessionState.SetBool("AirPiano.ConnectForReview",false);
                }
            }
            if(!SessionState.GetBool(Armed,false))return;
            if(!EditorApplication.isPlaying || EditorApplication.isCompiling)return;
            if(app==null){
                app=UnityEngine.Object.FindObjectOfType<BloomApp>();
                if(app==null || app.Serial==null)return;
                app.NewTake();app.SetGuide(false);app.UI.DismissMenus();
                app.Serial.Port="COM3";app.Serial.BaudRate=9600;
                app.Serial.Note+=OnNote;subscribed=true;
                started=EditorApplication.timeSinceStartup;app.Serial.Connect();
            }
            if(EditorApplication.timeSinceStartup-started<15)return;
            var serial=app.Serial;
            bool pass=serial.InputReady && app.Theme==(BloomTheme)SessionState.GetInt("AirPiano.HardwareProbe.Theme",0);
            string result="ARDUINO_PHYSICAL_"+(pass?"PASS":"FAIL")+
                " scene="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().name+" theme="+app.Theme+" state="+serial.State+" ready="+serial.InputReady+" device="+serial.Device+
                " zone="+serial.CurrentZone+" distance="+serial.DistanceCm+
                " notes="+notes+" zonesMask="+zones+" recorded="+app.RecordedCount+
                " status="+serial.Status+" error="+serial.LastError;
            File.WriteAllText(Path.GetFullPath("Reports/Logs/ArduinoUnityPhysicalResult.txt"),result);
            Debug.Log(result);
            if(subscribed)serial.Note-=OnNote;
            serial.Disconnect();SessionState.SetBool(Armed,false);
            SessionState.SetBool("AirPiano.HardwareProbe.Close",true);
            SessionState.SetInt("AirPiano.HardwareProbe.Exit",pass?0:2);
            EditorApplication.isPlaying=false;
        }
        static void OnNote(int note){notes++;zones|=1<<note;}
    }
}
