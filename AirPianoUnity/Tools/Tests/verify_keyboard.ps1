param([string]$LogName='KeyboardNative.log',[string]$ExtraArgs='',[string]$ModeFlags='-bloomKeyboardOnly')
$ErrorActionPreference='Stop'
$projectRoot=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$req=Join-Path $projectRoot 'Reports/Logs/keyboard-request.txt'
$done=Join-Path $projectRoot 'Reports/Logs/keyboard-done.txt'
$mouseReady=Join-Path $projectRoot 'Reports/Logs/mouse-ready.txt'
function Write-KeyboardAcknowledgement([string]$Path,[string]$Value){
 # The game polls this file. Use compatible sharing and retry only the acknowledgement, never the keys.
 for($attempt=0;$attempt -lt 80;$attempt++){
  $stream=$null;$writer=$null
  try{
   $share=[System.IO.FileShare]::ReadWrite -bor [System.IO.FileShare]::Delete
   $stream=[System.IO.FileStream]::new($Path,[System.IO.FileMode]::Create,[System.IO.FileAccess]::Write,$share)
   $writer=[System.IO.StreamWriter]::new($stream,[System.Text.UTF8Encoding]::new($false))
   $writer.Write($Value);$writer.Flush();return
  }catch [System.IO.IOException]{if($attempt -eq 79){throw};Start-Sleep -Milliseconds 25}
  finally{if($writer){$writer.Dispose()}elseif($stream){$stream.Dispose()}}
 }
}
foreach($p in @($req,$done,$mouseReady)){if(Test-Path -LiteralPath $p){Remove-Item -LiteralPath $p}}
if(-not ('NativePianoKeys' -as [type])){Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Threading;
public static class NativePianoKeys {
 [StructLayout(LayoutKind.Sequential)] public struct KEY {public ushort vk,scan;public uint flags,time;public IntPtr extra;}
 [StructLayout(LayoutKind.Explicit,Size=32)] public struct UNION {[FieldOffset(0)]public KEY key;}
 [StructLayout(LayoutKind.Sequential)] public struct INPUT {public uint type;public UNION data;}
 [DllImport("user32.dll")] static extern uint SendInput(uint n,INPUT[] values,int size);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr handle);
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr handle,int command);
 public static IntPtr Window;
 static void Key(int code,bool up){if(!up && GetForegroundWindow()!=Window)throw new Exception("Game lost focus; no keys sent to another app");var x=new INPUT{type=1};x.data.key.vk=(ushort)code;x.data.key.flags=up?2u:0u;if(SendInput(1,new[]{x},Marshal.SizeOf(typeof(INPUT)))!=1)throw new Exception("SendInput failed");}
 public static void Tap(int code){Key(code,false);Thread.Sleep(70);Key(code,true);Thread.Sleep(100);}
 public static void Hold(){Key(0x41,false);Thread.Sleep(800);Key(0x41,true);Thread.Sleep(100);}
}
'@
}
$exe=Join-Path $projectRoot 'Build/Windows/AirPiano.exe'
$log=Join-Path $projectRoot ('Reports/Logs/'+$LogName)
$native=Start-Process -FilePath $exe -ArgumentList "-bloomVerify $ModeFlags $ExtraArgs -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile $log" -WindowStyle Normal -PassThru
$focusDeadline=[DateTime]::UtcNow.AddSeconds(5)
while(!$native.HasExited -and $native.MainWindowHandle -eq [IntPtr]::Zero -and [DateTime]::UtcNow -lt $focusDeadline){Start-Sleep -Milliseconds 25;$native.Refresh()}
if(!$native.HasExited -and $native.MainWindowHandle -ne [IntPtr]::Zero){[void][NativePianoKeys]::ShowWindow($native.MainWindowHandle,9);[void][NativePianoKeys]::SetForegroundWindow($native.MainWindowHandle)}
$deadline=[DateTime]::UtcNow.AddMinutes(3)
$last=''
$mouseActivated=$false
while(!$native.HasExited -and [DateTime]::UtcNow -lt $deadline){
 if(!$mouseActivated -and (Test-Path -LiteralPath $mouseReady)){$native.Refresh();[void][NativePianoKeys]::ShowWindow($native.MainWindowHandle,9);[void][NativePianoKeys]::SetForegroundWindow($native.MainWindowHandle);$mouseActivated=$true;Write-Output 'MOUSE_GAME_FOCUSED'}
 if(Test-Path -LiteralPath $req){
  try{$line=([string](Get-Content -LiteralPath $req -Raw)).Trim()}catch{Start-Sleep -Milliseconds 25;continue}
  $parts=$line.Split('|')
  if($parts.Length -eq 2 -and $parts[0] -ne $last){
   $native.Refresh();$handle=$native.MainWindowHandle
   if($handle -eq [IntPtr]::Zero){Start-Sleep -Milliseconds 25;continue}
   [NativePianoKeys]::Window=$handle
   [void][NativePianoKeys]::ShowWindow($handle,9);[void][NativePianoKeys]::SetForegroundWindow($handle);Start-Sleep -Milliseconds 100
   if([NativePianoKeys]::GetForegroundWindow() -ne $handle){throw 'Game is not foreground; refusing keyboard injection'}
   $action=$parts[1]
   switch($action){
    'NOTES' {foreach($code in @(0x31,0x32,0x33,0x34,0x35,0x36,0x37,0x41,0x53,0x44,0x46,0x47,0x48,0x4A)){[NativePianoKeys]::Tap($code)}}
    'BLOCKED' {foreach($code in @(0x31,0x41,0x50,0x20,0x52,0x0D)){[NativePianoKeys]::Tap($code)}}
    'HOLD' {[NativePianoKeys]::Hold()}
    'P' {[NativePianoKeys]::Tap(0x50)}
    'R' {[NativePianoKeys]::Tap(0x52)}
    'A' {[NativePianoKeys]::Tap(0x41)}
    'SPACE' {[NativePianoKeys]::Tap(0x20)}
    'ENTER' {[NativePianoKeys]::Tap(0x0D)}
    'ESC' {[NativePianoKeys]::Tap(0x1B)}
    default {throw "Unknown action $action"}
   }
   Write-KeyboardAcknowledgement $done $parts[0]
   $last=$parts[0];Write-Output "KEYBOARD_SENT $last $action"
  }
 }
 Start-Sleep -Milliseconds 25;$native.Refresh()
}
if(!$native.HasExited){throw 'Keyboard test timed out'}
$native.WaitForExit();Write-Output "KEYBOARD_EXIT $($native.ExitCode)";exit $native.ExitCode
