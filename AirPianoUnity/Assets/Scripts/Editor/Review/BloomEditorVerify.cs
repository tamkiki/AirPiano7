using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DesertBloom.Editor
{
    [InitializeOnLoad]
    public static class BloomEditorVerify
    {
        const string Armed="DesertBloom.Verify.Armed";
        const string Result="DesertBloom.Verify.Result";
        const string Deadline="DesertBloom.Verify.Deadline";
        static BloomEditorVerify() { Attach(); }
        static void Attach() {
            Application.logMessageReceived-=OnLog;
            Application.logMessageReceived+=OnLog;
            EditorApplication.update-=Tick;
            EditorApplication.update+=Tick;
        }
        public static void Run() {
            BloomBuilder.VerifyProtocol();
            EditorSceneManager.OpenScene(BloomBuilder.Scene);
            SessionState.SetBool(Armed,true);
            SessionState.SetInt(Result,-1);
            SessionState.SetString(Deadline,DateTime.UtcNow.AddMinutes(4).ToString("O"));
            Attach();
            ConfigureGameView();
            EditorApplication.isPlaying=true;
        }
        static void OnLog(string message,string trace,LogType type) {
            if(!SessionState.GetBool(Armed,false))return;
            if(type==LogType.Exception || type==LogType.Error || type==LogType.Assert)SessionState.SetInt(Result,2);
            else if(message.StartsWith("BLOOM_RUNTIME_PASS") && SessionState.GetInt(Result,-1)<0)SessionState.SetInt(Result,0);
        }
        static void Tick() {
            string layoutRequest=System.IO.Path.Combine(Application.dataPath,"../Temp/RestoreLayout.request");
            if(System.IO.File.Exists(layoutRequest)) {
                System.IO.File.Delete(layoutRequest);
                var editorAssembly=typeof(EditorWindow).Assembly;
                foreach(var view in Resources.FindObjectsOfTypeAll<EditorWindow>())if(view.maximized)view.maximized=false;
                EditorWindow.GetWindow(editorAssembly.GetType("UnityEditor.SceneHierarchyWindow"));
                EditorWindow.GetWindow(editorAssembly.GetType("UnityEditor.ProjectBrowser"));
                EditorWindow.GetWindow(editorAssembly.GetType("UnityEditor.InspectorWindow"));
                Debug.Log("BLOOM_EDITOR_PANELS_RESTORED");
            }
            string exitRequest=System.IO.Path.Combine(Application.dataPath,"../Temp/ClarityExit.request");
            if(System.IO.File.Exists(exitRequest)) {
                if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;return;}
                EditorSceneManager.SaveOpenScenes();
                System.IO.File.Delete(exitRequest);
                EditorApplication.Exit(0);
                return;
            }
            if(!SessionState.GetBool(Armed,false))return;
            int result=SessionState.GetInt(Result,-1);
            if(result<0 && DateTime.TryParse(SessionState.GetString(Deadline,""),null,System.Globalization.DateTimeStyles.RoundtripKind,out var deadline) && DateTime.UtcNow>deadline)result=3;
            if(result<0)return;
            SessionState.SetInt(Result,result);
            if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;return;}
            SessionState.SetBool(Armed,false);
            Debug.Log(result==0?"BLOOM_EDITOR_PLAYMODE_PASS":"BLOOM_EDITOR_PLAYMODE_FAIL "+result);
            EditorApplication.Exit(result);
        }
        public static void OpenForReview() {
            OpenSceneForReview(BloomBuilder.Scene);
        }
        public static void OpenSceneForReview(string path) {
            EditorSceneManager.OpenScene(path);
            ConfigureGameView();
            EditorApplication.isPlaying=true;
        }
        public static void OpenArduinoForReview() {
            BloomBuilder.VerifyProtocol();
            OpenForReview();
        }
        [MenuItem("AirPiano/Open Project Assets")]
        public static void OpenOrganizedProject(){
            if(!EnsureReviewScene())return;
            foreach(var view in Resources.FindObjectsOfTypeAll<EditorWindow>())if(view.maximized)view.maximized=false;
            var scenes=AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets");
            Selection.activeObject=scenes;EditorGUIUtility.PingObject(scenes);
            EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.ProjectBrowser")).Focus();
            Debug.Log("AIRPIANO_ORGANIZED_PROJECT_READY flower scene open / categorized Assets folders visible / editing mode");
        }
        [MenuItem("AirPiano/Show Scene Hierarchy")]
        public static void OpenHierarchyForReview(){
            if(!EnsureReviewScene())return;
            foreach(var view in Resources.FindObjectsOfTypeAll<EditorWindow>())if(view.maximized)view.maximized=false;
            var root=UnityEngine.Object.FindObjectOfType<AirPianoScene>().gameObject;
            Selection.activeGameObject=root;
            var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.SceneHierarchyWindow");
            var window=EditorWindow.GetWindow(type);
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
            object hierarchy=window;var method=type.GetMethod("SetExpandedRecursive",flags,null,new[]{typeof(int),typeof(bool)},null);
            if(method==null){hierarchy=type.GetField("m_SceneHierarchy",flags)?.GetValue(window);method=hierarchy?.GetType().GetMethod("SetExpandedRecursive",flags,null,new[]{typeof(int),typeof(bool)},null);}
            if(method!=null)method.Invoke(hierarchy,new object[]{root.GetInstanceID(),true});
            window.Focus();window.Repaint();
            Debug.Log("AIRPIANO_HIERARCHY_READY authored Managers / Cameras / Canvas / EventSystem; expanded="+(method!=null));
        }
        static bool EnsureReviewScene(){
            if(EditorApplication.isPlayingOrWillChangePlaymode || UnityEngine.Object.FindObjectOfType<AirPianoScene>()!=null)return true;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return false;
            EditorSceneManager.OpenScene(BloomBuilder.Scene);return true;
        }
        public static void ImportVivaAndBuild() {
            BloomCatalog.Initialize();
            int index=BloomCatalog.ImportVivaDemo(System.IO.Path.GetFullPath("Reference/Scores/viva-la-vida-demo.mid"));
            var song=BloomSongs.All[index];
            if(song.Notes.Length!=29 || song.Semitones[0]!=5 || song.Semitones[3]!=3 || song.Semitones[6]!=7)throw new Exception("Viva chorus import mismatch");
            Debug.Log("BLOOM_VIVA_LOCAL_IMPORT_PASS 29 chorus notes / source track 5 / skip 38 / "+BloomCatalog.ImportDirectory);
            BloomBuilder.Build();
        }
        static void ConfigureGameView() {
            var gameView=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            var window=EditorWindow.GetWindow(gameView);
            var serialized=new SerializedObject(window);
            var lowResolution=serialized.FindProperty("m_LowResolutionForAspectRatios");
            if(lowResolution!=null) {
                if(lowResolution.propertyType==SerializedPropertyType.Boolean)lowResolution.boolValue=false;
                else if(lowResolution.isArray)for(int i=0;i<lowResolution.arraySize;i++) {
                    var item=lowResolution.GetArrayElementAtIndex(i);
                    if(item.propertyType==SerializedPropertyType.Boolean)item.boolValue=false;
                    else if(item.propertyType==SerializedPropertyType.Integer)item.intValue=0;
                }
            }
            var zoom=serialized.FindProperty("m_ZoomArea.m_Scale");if(zoom!=null)zoom.vector2Value=Vector2.one;
            var defaultScale=serialized.FindProperty("m_defaultScale");if(defaultScale!=null)defaultScale.floatValue=1;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            window.Show();window.maximized=false;
            window.Focus();
            window.Repaint();
            Debug.Log("BLOOM_GAMEVIEW_NATIVE_RESOLUTION low-resolution preview disabled; zoom reset");
        }
    }
}
