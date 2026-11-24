using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace DesertBloom {
    public static class FlowerRenderVerify {
        static void Check(bool valid,string message){if(!valid)throw new Exception("FLOWER_RENDER_FAIL "+message);Debug.Log("FLOWER_RENDER_CHECK "+message);}
        static IEnumerator Frame(BloomApp app){
            double until=Time.realtimeSinceStartupAsDouble+10;
            while(app.SceneNavigation.IsLoading && Time.realtimeSinceStartupAsDouble<until)yield return null;
            Check(!app.SceneNavigation.IsLoading,"scene load completes");
            Canvas.ForceUpdateCanvases();yield return null;yield return new WaitForEndOfFrame();
            var flower=app.SceneLayout.Flowers;
            Check(flower!=null && flower.canvasRenderer!=null,"flower owns a CanvasRenderer");
            var mesh=flower.canvasRenderer.GetMesh();Check(mesh!=null && mesh.vertexCount>10000,"non-empty flower mesh submitted to renderer");
            var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);image.Apply();
            var stage=app.SceneLayout.Viewport;
            var point=app.UI.Canvas.worldCamera.WorldToScreenPoint(stage.TransformPoint(new Vector3(1200-640,360-650,0)));
            var ground=image.GetPixel(Mathf.Clamp(Mathf.RoundToInt(point.x),0,image.width-1),Mathf.Clamp(Mathf.RoundToInt(point.y),0,image.height-1));
            UnityEngine.Object.Destroy(image);
            Check(ground.r>ground.b+.08f,"screen shows warm desert ground, not the empty camera background; pixel="+ground);
        }
        public static IEnumerator Run(BloomApp app,string folder){
            app.UI.DismissMenus();app.NewTake();app.SetTheme(BloomTheme.Flowers);
            yield return Frame(app);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Flower-Restored.png"));
            for(int i=0;i<3;i++){
                app.SetTheme(BloomTheme.Dino);while(app.SceneNavigation.IsLoading)yield return null;
                app.SetTheme(BloomTheme.Flowers);yield return Frame(app);
            }
            int before=app.RecordedCount;app.SetGuide(false);
            for(int i=0;i<7;i++){app.TriggerNote(i);yield return new WaitForSeconds(.04f);}
            Check(app.RecordedCount==before+7,"all seven flower keys remain playable");
            yield return new WaitForSeconds(.2f);
            Debug.Log("FLOWER_RENDER_PASS direct flower startup / real submitted mesh / screen pixels / 3 scene round trips / 7 inputs");
        }
    }
}
