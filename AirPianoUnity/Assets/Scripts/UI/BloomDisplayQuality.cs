using UnityEngine;
using UnityEngine.UI;
namespace DesertBloom {
 public static class BloomDisplayQuality {
  public static void Apply(AirPianoSceneLayout layout){
   QualitySettings.globalTextureMipmapLimit=0;
   QualitySettings.resolutionScalingFixedDPIFactor=1;
   var descriptor=new RenderTextureDescriptor(32,32,RenderTextureFormat.ARGB32,24){msaaSamples=4};
   int samples=SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor);
   QualitySettings.antiAliasing=samples>1?samples:0;
   ScalableBufferManager.ResizeBuffers(1,1);
   if(layout==null)return;
   if(layout.MainCamera!=null){layout.MainCamera.allowDynamicResolution=false;layout.MainCamera.allowMSAA=true;layout.MainCamera.allowHDR=false;}
   if(layout.Canvas!=null){
    layout.Canvas.pixelPerfect=false; // Keep fractional-scale movement smooth; text uses SDF.
    var scaler=layout.Canvas.GetComponent<CanvasScaler>();
    if(scaler!=null){scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;scaler.referencePixelsPerUnit=100;}
   }
  }
 }
}
