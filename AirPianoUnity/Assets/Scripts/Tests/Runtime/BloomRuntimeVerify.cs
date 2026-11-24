using System.Collections;
using System.IO;
using UnityEngine;
namespace DesertBloom {
 public sealed class BloomRuntimeVerify:MonoBehaviour {
  IEnumerator Start(){Application.logMessageReceived+=(message,trace,type)=>{if(type==LogType.Exception || type==LogType.Error || type==LogType.Assert)Application.Quit(2);};var app=GetComponent<BloomApp>();yield return new WaitUntil(()=>UnityEngine.Rendering.SplashScreen.isFinished);yield return new WaitForSeconds(1);
   string folder=Path.GetFullPath(Path.Combine(Application.dataPath,Application.isEditor?"../Reports/Logs":"../../../Reports/Logs"));Directory.CreateDirectory(folder);
   if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-airPianoSlowPlayOnly"))yield return PlayOnCueVerify.SlowRun(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-airPianoPlayOnCueOnly"))yield return PlayOnCueVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-airPianoFlowerOnly"))yield return FlowerRenderVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-airPianoScenesOnly"))yield return AirPianoSceneVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomArduinoOnly"))yield return ArduinoInputVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomHarmonyOnly"))yield return BloomHarmonyVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomDemoOnly"))yield return BloomDemoVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomDinoUXOnly"))yield return BloomDinoUXVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomTempoOnly"))yield return BloomTempoVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomDinoOnly"))yield return BloomDinoVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomKeyboardOnly"))yield return BloomKeyboardVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomControlsOnly"))yield return BloomAllControlsVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomScoringOnly"))yield return BloomScoringVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomClickOnly"))yield return BloomClickVerify.Run(app,folder);
   else if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-bloomHighlightsOnly"))yield return BloomHighlightVerify.Run(app,folder);
   else yield return BloomFiveLevelVerify.Run(app,folder);
   Debug.Log("BLOOM_RUNTIME_PASS five songs / three instruments / native pointer and audio");yield return new WaitForSeconds(.3f);Application.Quit(0);
  }
 }
}
