using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DesertBloom.Editor {
    public static class AirPianoProjectVerify {
        public static void Run(){
            VerifyScene(BloomBuilder.Scene,BloomTheme.Flowers);
            VerifyScene(BloomBuilder.DinoScene,BloomTheme.Dino);
            EditorSceneManager.OpenScene(BloomBuilder.Scene);
            if(EditorBuildSettings.scenes.Length!=2)throw new Exception("Expected exactly two build scenes");
            Debug.Log("AIRPIANO_PROJECT_STRUCTURE_PASS both scene entry configurations / no missing scene scripts / two build scenes");
        }
        static void VerifyScene(string path,BloomTheme theme){
            var scene=EditorSceneManager.OpenScene(path);
            int count=0;
            foreach(var root in scene.GetRootGameObjects()){
                foreach(var child in root.GetComponentsInChildren<Transform>(true))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject)!=0)throw new Exception("Missing script in "+path);
                foreach(var graphic in root.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
                    if(graphic.GetComponent<CanvasRenderer>()==null)throw new Exception("Missing CanvasRenderer: "+graphic.name+" in "+path);
                foreach(var entry in root.GetComponentsInChildren<AirPianoScene>(true)){
                    count++;if(entry.Presentation!=theme)throw new Exception("Wrong presentation in "+path);
                    var layout=entry.Layout;
                    if(layout==null || layout.GameManager==null || layout.ArduinoManager==null || layout.AudioManager==null || layout.GameModeManager==null || layout.SceneManager==null || layout.MainCamera==null || layout.BackgroundCamera==null || layout.Canvas==null || layout.SceneObjects==null || layout.Panels==null || layout.PianoKeyboard==null || layout.Overlays==null)throw new Exception("Missing authored hierarchy reference in "+path);
                    if(layout.PianoKeyboard.Find("Seven piano keys").childCount!=7)throw new Exception("Missing authored keys in "+path);
                    if(layout.AuthoredUIElements==null || layout.AuthoredUIElements.Length<20)throw new Exception("Missing authored UI identity list in "+path);
                    if(layout.GameManager.transform.parent.name!="Managers" || layout.MainCamera.transform.parent.name!="Cameras" || layout.Canvas.gameObject.name!="Canvas")throw new Exception("Wrong object grouping in "+path);
                    if(root.GetComponentsInChildren<Camera>(true).Length!=2 || root.GetComponentsInChildren<Canvas>(true).Length!=1 || root.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true).Length!=1)throw new Exception("Duplicate or missing scene systems in "+path);
                    if(theme==BloomTheme.Flowers && layout.Flowers==null || theme==BloomTheme.Dino && layout.Dino==null)throw new Exception("Missing authored visual in "+path);
                }
            }
            if(count!=1)throw new Exception("Expected one entry in "+path);
        }
        public static void RepairRenderersAndBuild(){
            foreach(var path in new[]{BloomBuilder.Scene,BloomBuilder.DinoScene}){
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var root in scene.GetRootGameObjects())foreach(var graphic in root.GetComponentsInChildren<UnityEngine.UI.Graphic>(true)){
                    var renderer=graphic.GetComponent<CanvasRenderer>();
                    if(renderer==null)renderer=graphic.gameObject.AddComponent<CanvasRenderer>();
                    renderer.hideFlags=HideFlags.None;EditorUtility.SetDirty(renderer);EditorUtility.SetDirty(graphic.gameObject);
                }
                // RequireComponent may already add it during import; still persist that repair.
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            Run();BloomBuilder.Build();
        }
    }
}
