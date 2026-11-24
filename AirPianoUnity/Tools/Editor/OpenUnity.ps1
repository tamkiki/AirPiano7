$ErrorActionPreference='Stop'
$projectPath=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
if(!(Test-Path -LiteralPath (Join-Path $projectPath 'ProjectSettings/ProjectVersion.txt'))){throw 'Unity project not found.'}
$editorPath=Join-Path ('D:'+ [char]92 + [char]19979 + [char]36733 + 'APP') 'unity/2022.3.39f1/Editor/Unity.exe'
if(!(Test-Path -LiteralPath $editorPath)){$editorPath='C:\Program Files\Unity\Hub\Editor\2022.3.39f1\Editor\Unity.exe'}
if(!(Test-Path -LiteralPath $editorPath)){throw 'Unity 2022.3.39f1 not found. Open AirPianoUnity using Unity Hub.'}
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class AirPianoEditorWindow {
 [DllImport("user32.dll")] public static extern bool ShowWindowAsync(IntPtr window,int command);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr window);
}
'@
$editor=Get-Process Unity -ErrorAction SilentlyContinue | Where-Object {$_.MainWindowTitle -like 'AirPianoUnity -*'} | Select-Object -First 1
if($editor){
 [AirPianoEditorWindow]::ShowWindowAsync($editor.MainWindowHandle,9) | Out-Null
 [AirPianoEditorWindow]::SetForegroundWindow($editor.MainWindowHandle) | Out-Null
}else{
 Start-Process -FilePath $editorPath -ArgumentList ('-projectPath "'+$projectPath+'" -executeMethod DesertBloom.Editor.BloomEditorVerify.OpenOrganizedProject') -WindowStyle Normal
}
