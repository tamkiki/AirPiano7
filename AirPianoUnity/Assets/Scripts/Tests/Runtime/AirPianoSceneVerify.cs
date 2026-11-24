using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace DesertBloom {
    public static class AirPianoSceneVerify {
        static void Check(bool valid,string message){if(!valid)throw new Exception("SCENE_SPLIT_FAIL "+message);Debug.Log("SCENE_SPLIT_CHECK "+message);}
        static IEnumerator WaitForScene(BloomApp app,BloomTheme theme){
            double deadline=Time.realtimeSinceStartupAsDouble+10;
            while(app.SceneNavigation.IsLoading && Time.realtimeSinceStartupAsDouble<deadline)yield return null;
            // Destroy is deferred until the end of the frame.
            yield return null;yield return null;
            Check(UnityEngine.Object.FindObjectsOfType<AirPianoScene>(true).Length==1,"no inactive duplicate scene roots remain");
            Check(System.Array.TrueForAll(UnityEngine.Object.FindObjectsOfType<Transform>(true),t=>!t.name.Contains("Legacy Dream")),"retired background is never created");
            Check(!app.SceneNavigation.IsLoading && SceneManager.GetActiveScene().name==AirPianoSceneNavigation.SceneName(theme),"actual Unity scene loaded: "+theme);
            Check(UnityEngine.Object.FindObjectsOfType<BloomApp>().Length==1,"one shared session");
            Check(UnityEngine.Object.FindObjectsOfType<EventSystem>().Length==1,"one persistent input system");
            Check(UnityEngine.Object.FindObjectsOfType<AudioListener>().Length==1,"one audio listener");
            Check(app.UI!=null && app.Serial!=null && app.Audio!=null,"UI/audio/Arduino references survive");
        }
        public static IEnumerator Run(BloomApp app,string folder){
            Check(SceneManager.sceneCountInBuildSettings==2,"build contains exactly two scenes");
            Check(app.SceneLayout!=null && app.transform.parent.name=="Managers","authored manager hierarchy used");
            Check(app.Audio.gameObject.name=="AudioManager" && app.Serial.gameObject.name=="ArduinoManager" && app.Challenge.gameObject.name=="GameModeManager","separate functional managers");
            Check(app.UI.Canvas.gameObject.name=="Canvas" && app.Viewport.gameObject.name=="MainCamera","authored Canvas and camera reused");
            Check(app.UI.PianoKeys.Length==7 && app.UI.PianoKeys[0].transform.parent.parent.name=="Piano Keyboard","authored keyboard hierarchy reused");
            app.NewTake();app.SetGuide(false);app.SetInstrument(BloomInstrument.Guitar);app.TriggerNote(0);app.TriggerNote(3);
            yield return new WaitForSeconds(.1f);
            var serial=app.Serial;var audio=app.Audio;var ui=app.UI;int recorded=app.RecordedCount;
            app.SetTheme(BloomTheme.Dino);yield return WaitForScene(app,BloomTheme.Dino);
            Check(app.RecordedCount==recorded && app.Instrument==BloomInstrument.Guitar,"recording and sound settings preserved");
            Check(app.Serial==serial && app.Audio==audio && app.UI==ui,"same serial/audio/UI instances");
            app.SetTheme(BloomTheme.Flowers);yield return WaitForScene(app,BloomTheme.Flowers);
            app.SetTheme(BloomTheme.Dino);yield return null;app.SetTheme(BloomTheme.Flowers);app.SetTheme(BloomTheme.Dino);
            yield return WaitForScene(app,BloomTheme.Dino);
            app.SelectSong(0);app.Challenge.StartRun();
            var engine=app.Challenge.Engine;double origin=engine.Origin;
            app.SetTheme(BloomTheme.Flowers);yield return WaitForScene(app,BloomTheme.Flowers);
            Check(app.Challenge.Active && app.Challenge.Engine==engine && engine.Origin==origin,"live challenge timing preserved during scene switch");
            app.NewTake();app.StartDemo();yield return new WaitForSeconds(.15f);
            app.SetTheme(BloomTheme.Dino);yield return WaitForScene(app,BloomTheme.Dino);
            Check(app.Demo,"demo continues across scene switch");app.StopPlayback();
            app.SetGuide(false);app.NewTake();app.TriggerNote(6);yield return new WaitForSeconds(.1f);
            Check(app.RecordedCount==1 && app.RecordedNotes[0].Note==6,"seventh key works after repeated scene loads");
            Debug.Log("SCENE_SPLIT_PASS two actual scenes / persistent recording-audio-serial-UI / rapid changes / challenge-Demo timing / no duplicates");
        }
    }
}
