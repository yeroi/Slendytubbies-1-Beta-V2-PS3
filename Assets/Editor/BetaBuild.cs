using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
public static class BetaBuild {
 static string[] Paths(){return EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();}
 public static void Check(){
 Debug.Log("BETA scenes "+Paths().Length);
 foreach(var path in Paths()){
 var scene=EditorSceneManager.OpenScene(path);
 int lost=0;
 foreach(var root in scene.GetRootGameObjects()) foreach(var tr in root.GetComponentsInChildren<Transform>(true))
 foreach(var c in tr.GetComponents<Component>())if(c==null){if(lost<3)Debug.Log("BETA lost "+tr.name);lost++;}
 foreach(var t in Object.FindObjectsOfType<Terrain>()){
 var data=t.terrainData;
 if(data) Debug.Log("BETA world "+data.name+" trees "+data.treeInstanceCount+" layers "+data.splatPrototypes.Length+" details "+data.detailPrototypes.Length);
 }
 Debug.Log("BETA "+path+" roots "+scene.rootCount+" lost "+lost+" cameras "+Camera.allCamerasCount+" renderers "+Object.FindObjectsOfType<Renderer>().Length);
 }
 }
 public static void PS3(){
 PlayerSettings.bundleVersion="1.0.1";
 VisualSound.Ensure();
 var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
 so.FindProperty("ps3DLCConfigPath").stringValue="DLCconfig.txt";
 so.ApplyModifiedProperties();AssetDatabase.SaveAssets();
 EditorUserBuildSettings.sceBuildSubtarget=SCEBuildSubtarget.HddTitle;
 EditorUserBuildSettings.development=false;
 SL1TerrainBuild.ApplyTarget();
 Build("ExportOnline/SLTB00002",BuildTarget.PS3);
 }
 public static void PC(){
 PlayerSettings.bundleVersion="1.0.1";
 PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultIsFullScreen=false;PlayerSettings.runInBackground=true;
 Build("PC/SL1_V2.exe",BuildTarget.StandaloneWindows64);
 }
 static void Build(string name,BuildTarget target){
 string path=Path.GetFullPath("../"+name);Directory.CreateDirectory(Path.GetDirectoryName(path));
 if(Paths().Length!=11)throw new System.Exception("Faltan escenas");
 var result=BuildPipeline.BuildPlayer(Paths(),path,target,BuildOptions.None);
 if(!string.IsNullOrEmpty(result))throw new System.Exception(result);
 Debug.Log("BUILD PASS "+target);
 }
}
