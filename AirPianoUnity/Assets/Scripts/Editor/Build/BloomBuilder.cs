using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DesertBloom.Editor
{
    public static class BloomBuilder
    {
        public const string Scene="Assets/Scenes/DesertFlower.unity";
        public const string DinoScene="Assets/Scenes/DinoOrchard.unity";
        static void EnsureTextResources() {
            if(UnityEngine.Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/LiberationSans SDF")!=null)return;
            throw new Exception("Missing bundled TMP Essential Resources under Assets/Plugins/TextMesh Pro. Restore these project assets before building.");
        }
        static void EnsurePiano() {
            foreach(string guid in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio/Resources/Piano"})) {
                var importer=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                var sample=importer.defaultSampleSettings;
                if(!importer.forceToMono || sample.loadType!=AudioClipLoadType.DecompressOnLoad || sample.compressionFormat!=AudioCompressionFormat.PCM || sample.sampleRateOverride!=24000) {
                    importer.forceToMono=true;sample.loadType=AudioClipLoadType.DecompressOnLoad;sample.compressionFormat=AudioCompressionFormat.PCM;sample.sampleRateSetting=AudioSampleRateSetting.OverrideSampleRate;sample.sampleRateOverride=24000;
                    importer.defaultSampleSettings=sample;importer.SaveAndReimport();
                }
            }
            if(AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio/Resources/Piano"}).Length<9)throw new Exception("Recorded piano samples are incomplete");
            foreach(string guid in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Audio/Resources/Instruments"})) {
                var importer=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));var sample=importer.defaultSampleSettings;
                if(!importer.forceToMono || sample.compressionFormat!=AudioCompressionFormat.PCM || sample.loadType!=AudioClipLoadType.DecompressOnLoad || sample.sampleRateOverride!=24000) {
                    importer.forceToMono=true;sample.loadType=AudioClipLoadType.DecompressOnLoad;sample.compressionFormat=AudioCompressionFormat.PCM;sample.sampleRateSetting=AudioSampleRateSetting.OverrideSampleRate;sample.sampleRateOverride=24000;importer.defaultSampleSettings=sample;importer.SaveAndReimport();
                }
            }
        }
        [MenuItem("AirPiano/Tools/Recreate Scenes")]
        public static void CreateScene() {
            EnsureTextResources();EnsurePiano();
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            CreatePresentationScene(Scene,"Desert Flower",BloomTheme.Flowers);
            CreatePresentationScene(DinoScene,"Dino Orchard",BloomTheme.Dino);
            ConfigureScenes();
            EditorSceneManager.OpenScene(Scene);
            PlayerSettings.companyName="Air Piano";PlayerSettings.productName="Desert Bloom";
            PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.runInBackground=true;PlayerSettings.resizableWindow=true;
            PlayerSettings.SplashScreen.show=false;
            QualitySettings.antiAliasing=8;
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Standalone,ApiCompatibilityLevel.NET_Unity_4_8);
            AssetDatabase.SaveAssets();Debug.Log("BLOOM_SCENE_READY "+Scene);
        }
        static void CreatePresentationScene(string path,string title,BloomTheme theme){
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            AirPianoHierarchyBuilder.Create(theme);
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),path);
        }
        public static void ConfigureScenes(){EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true),new EditorBuildSettingsScene(DinoScene,true)};}
        [MenuItem("AirPiano/Open Desert Flower")]
        public static void OpenFlowers(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(Scene);}
        [MenuItem("AirPiano/Open Dino Orchard")]
        public static void OpenDino(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(DinoScene);}
        [MenuItem("AirPiano/Build Windows")]
        public static void Build() {
            BloomDisplaySetup.ConfigureProject();BloomCatalog.Initialize();
            VerifyOptionalDevelopmentRules();
            EnsureTextResources();EnsurePiano();
            if(!File.Exists(Scene) || !File.Exists(DinoScene))CreateScene();
            ConfigureScenes();
            VerifyProtocol();VerifyOptionalDevelopmentRules();Directory.CreateDirectory("Build/Windows");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{Scene,DinoScene},locationPathName="Build/Windows/AirPiano.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed: "+report.summary.result);
            Debug.Log("BLOOM_BUILD_PASS "+report.summary.totalSize);
            if(File.Exists("Assets/Music/Resources/Scores/ATTRIBUTION.txt"))File.Copy("Assets/Music/Resources/Scores/ATTRIBUTION.txt","Build/Windows/Score-Licenses.txt",true);
            CopyInstrumentSources();
        }
        static void CopyInstrumentSources() {
            string target="Build/Windows/Instrument-Sources";Directory.CreateDirectory(target+"/Kantele");
            File.Copy("Assets/Audio/Resources/Instruments/ATTRIBUTION.txt","Build/Windows/Instrument-Licenses.txt",true);
            foreach(string path in Directory.GetFiles("Reference/Instruments/Licenses"))File.Copy(path,Path.Combine(target,Path.GetFileName(path)),true);
            foreach(string path in Directory.GetFiles("Reference/Instruments/Kantele","*.wav"))File.Copy(path,Path.Combine(target,"Kantele",Path.GetFileName(path)),true);
            File.Copy("Tools/Audio/prepare_instrument_samples.py",target+"/prepare_instrument_samples.py",true);
            File.Copy("Assets/Audio/Resources/Instruments/banks.json",target+"/banks.json",true);
            File.Copy("Assets/Audio/Resources/Instruments/tuning.json",target+"/tuning.json",true);
            File.Copy("Tools/Audio/calibrate_pitch.py",target+"/calibrate_pitch.py",true);
        }
        static void VerifyOptionalDevelopmentRules(){
            var verification=typeof(BloomApp).Assembly.GetType("DesertBloom.BloomFiveLevelVerify");
            if(verification!=null)verification.GetMethod("Rules").Invoke(null,null);
        }
        public static void SetupAndBuild(){CreateScene();Build();}
        public static void VerifyProtocol() {
            var protocol=new BloomProtocol();var gate=new BloomNoteGate();var notes=new List<int>();Action<int> accept=n=>gate.Receive(n,notes.Add);
            protocol.Feed("NO",accept);protocol.Feed("TE,0,25.0\r\nNOTE,0,25\nNOTE,-1,-1\nNOTE,0,25\nNOTE,6,160\n",accept);
            protocol.Feed("NOTE,7,20\nNOTE,2,NaN\nNOTE,2,Infinity\nNOTE,-1,2\nnoise\n"+new string('x',200)+"\nNOTE,3,80\n",accept);
            protocol.Feed("INFO,AIRPIANO_MEGA2560,1\nSTATE,0,25.0\nSTATE,-1,-1.0\n",accept);
            if(string.Join(",",notes)!="0,0,6,3")throw new Exception("Protocol/gate failed: "+string.Join(",",notes));
            int[] valid={-1,0,1,2,3,4,5,6};foreach(int n in valid)if(!BloomProtocol.Parse("NOTE,"+n+","+(n<0?"-1":"30"),out _))throw new Exception("Valid message rejected");
            if(Mathf.Abs(BloomData.Frequency(9)-440)>.001f || Mathf.Abs(BloomData.Frequency(0)-261.6256f)>.001f || BloomData.Frequency(0,true)!=BloomData.Frequency(0,false))throw new Exception("Standard piano tuning failed");
            Debug.Log("BLOOM_PROTOCOL_PASS fragmented CRLF, invalid/oversized messages, held notes, releases, seven notes, tuning, Mega INFO/STATE ignored");
        }
    }
}
