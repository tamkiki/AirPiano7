using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;
namespace DesertBloom {
 // Verification only: real operating-system mouse events, never used by the game controller.
 public static class BloomNativeMouse {
  [StructLayout(LayoutKind.Sequential)]struct Point {public int X,Y;}
  [StructLayout(LayoutKind.Sequential)]struct Rect {public int Left,Top,Right,Bottom;}
  [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out Rect rect);
  [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr h,ref Point point);
  [DllImport("user32.dll")]static extern bool SetCursorPos(int x,int y);
  [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint process);
  [DllImport("user32.dll")]static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
  public static bool Enabled=>Application.platform==RuntimePlatform.WindowsPlayer && Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-bloomRealMouse");
  static IntPtr Window {get{var h=GetForegroundWindow();GetWindowThreadProcessId(h,out uint owner);if(owner!=(uint)Process.GetCurrentProcess().Id)throw new InvalidOperationException("Mouse verification requires the game's foreground window; current owner="+owner);return h;}}
  public static void Move(Vector2 position){var h=Window;if(h==IntPtr.Zero || GetForegroundWindow()!=h)throw new InvalidOperationException("Mouse verification needs the game in foreground; no events sent elsewhere.");GetClientRect(h,out var r);var p=new Point{X=Mathf.RoundToInt(position.x*(r.Right-r.Left)/Screen.width),Y=Mathf.RoundToInt((Screen.height-1-position.y)*(r.Bottom-r.Top)/Screen.height)};ClientToScreen(h,ref p);SetCursorPos(p.X,p.Y);}
  public static void Down(){if(GetForegroundWindow()!=Window)throw new InvalidOperationException("Game lost focus before mouse down.");mouse_event(2,0,0,0,UIntPtr.Zero);}
  public static void Up(){mouse_event(4,0,0,0,UIntPtr.Zero);}
 }
}
