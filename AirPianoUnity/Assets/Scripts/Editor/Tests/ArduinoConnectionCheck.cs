using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DesertBloom.Editor {
    // Check the live editor session without closing it or resetting the performance.
    [InitializeOnLoad]
    public static class ArduinoConnectionCheck {
        const string Armed="AirPiano.LiveArduinoCheck";
        static ArduinoInput serial;
        static double began,lastWrite;
        static int notes,zoneMask;
        [Serializable] class Report {
            public string utc,port,device,state,status,error;
            public bool ready,hasData,finished;
            public int zone,notes,zoneMask;
            public double distanceCm,lastPacketAgeSeconds;
        }
        static ArduinoConnectionCheck(){EditorApplication.update+=Tick;}
        [MenuItem("AirPiano/Arduino/Check Connection")]
        public static void Run(){SessionState.SetBool(Armed,true);}
        static void Count(int note){notes++;zoneMask|=1<<note;}
        static void Tick(){
            string request=Path.GetFullPath("Temp/ArduinoCheck.request");
            if(File.Exists(request)){
                try{File.Delete(request);}catch(IOException){return;}
                Run();
            }
            if(!SessionState.GetBool(Armed,false) || EditorApplication.isCompiling)return;
            if(!EditorApplication.isPlaying){EditorApplication.isPlaying=true;return;}
            if(serial==null){
                var app=UnityEngine.Object.FindObjectOfType<BloomApp>();
                if(app==null || app.Serial==null)return;
                serial=app.Serial;notes=zoneMask=0;began=EditorApplication.timeSinceStartup;lastWrite=0;
                serial.Note+=Count;
                if(serial.Port!="COM3"){serial.Disconnect();serial.Port="COM3";}
                if(!serial.Running)serial.Connect();
            }
            bool done=EditorApplication.timeSinceStartup-began>=20;
            if(!done && EditorApplication.timeSinceStartup-lastWrite<.5)return;
            lastWrite=EditorApplication.timeSinceStartup;
            var report=new Report{utc=DateTime.UtcNow.ToString("O"),port=serial.Port,device=serial.Device,state=serial.State.ToString(),status=serial.Status,error=serial.LastError,ready=serial.InputReady,hasData=serial.HasData,finished=done,zone=serial.CurrentZone,distanceCm=serial.DistanceCm,notes=notes,zoneMask=zoneMask,lastPacketAgeSeconds=double.IsInfinity(serial.LastPacketAgeSeconds)?-1:serial.LastPacketAgeSeconds};
            Directory.CreateDirectory("Reports/Logs");File.WriteAllText("Reports/Logs/ArduinoLiveConnection.json",JsonUtility.ToJson(report,true));
            if(done){serial.Note-=Count;SessionState.SetBool(Armed,false);Debug.Log("ARDUINO_LIVE_CHECK "+(report.ready?"PASS":"FAIL")+" "+report.status+" notes="+notes);serial=null;}
        }
    }
}
