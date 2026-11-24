using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace DesertBloom {
 public static class BloomKeyboardVerify {
  static int stage;
  static void Check(bool ok,string text){if(!ok){Application.Quit(2);throw new Exception("BLOOM_KEYBOARD_FAIL "+text);}Debug.Log("BLOOM_KEYBOARD_CHECK "+text);}
  static string ReadDone(string path){try{using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))using(var reader=new StreamReader(stream))return reader.ReadToEnd().Trim();}catch(IOException){return "";}}
  static IEnumerator Send(string folder,string action){string id=(++stage).ToString();File.WriteAllText(Path.Combine(folder,"keyboard-request.txt"),id+"|"+action);double end=Time.realtimeSinceStartupAsDouble+15;while(ReadDone(Path.Combine(folder,"keyboard-done.txt"))!=id && Time.realtimeSinceStartupAsDouble<end)yield return null;Check(Time.realtimeSinceStartupAsDouble<end,"OS keyboard injection completed "+action);yield return new WaitForSeconds(.12f);}
  public static IEnumerator Run(BloomApp app,string folder){
   stage=0;app.UI.DismissMenus();app.NewTake();app.SetGuide(false);app.UseOriginalSound();
   yield return Send(folder,"NOTES");Check(app.RecordedCount==14,"all seven number keys and seven letter keys trigger once");
   int count=app.RecordedCount;yield return Send(folder,"HOLD");Check(app.RecordedCount==count+1,"holding a physical key produces one note");
   yield return Send(folder,"P");Check(app.Demo,"P starts demo");yield return Send(folder,"P");Check(!app.Replay,"P stops demo");
   yield return Send(folder,"SPACE");Check(app.TakeReplay,"Space starts recorded replay");yield return Send(folder,"SPACE");Check(!app.Replay,"Space stops recorded replay");
   yield return Send(folder,"P");yield return Send(folder,"R");Check(!app.Replay && app.PendingCount==0 && app.RecordedCount==count+1,"R resets sound and preserves recorded notes");
   yield return Send(folder,"ENTER");Check(app.Challenge.Active,"Enter starts challenge");yield return Send(folder,"ENTER");Check(app.Challenge.ResultsVisible,"Enter ends challenge");yield return Send(folder,"ESC");Check(!app.Challenge.ResultsVisible && !app.Challenge.Active,"Escape closes results");
   app.NewTake();app.UI.BrowseSongsButton.onClick.Invoke();yield return Send(folder,"BLOCKED");Check(app.RecordedCount==0 && !app.Replay && !app.Challenge.Active && app.UI.LibraryVisible,"song modal blocks note and gameplay shortcuts");yield return Send(folder,"ESC");Check(!app.UI.LibraryVisible,"Escape closes songs");
   app.UI.InstrumentButton.onClick.Invoke();yield return Send(folder,"BLOCKED");Check(app.RecordedCount==0 && !app.Replay && !app.Challenge.Active && app.UI.SoundMenuVisible,"sound modal blocks note and gameplay shortcuts");yield return Send(folder,"ESC");Check(!app.UI.SoundMenuVisible,"Escape closes sound");
   app.UI.PortInput.ActivateInputField();yield return null;yield return null;Check(app.UI.EditingPort,"COM field holds text focus");yield return Send(folder,"A");Check(app.RecordedCount==0 && app.UI.PortInput.text.Length>0,"typing COM text does not play notes");
   yield return Send(folder,"ENTER");Check(!app.Challenge.Active && !app.Challenge.ResultsVisible,"Enter submitting COM text must not start a game");
   app.UI.DismissMenus();app.UI.PortInput.text="";app.NewTake();app.SelectSong(0);Debug.Log("BLOOM_KEYBOARD_PASS 14 note shortcuts / hold / demo / replay / reset / challenge / Escape / modal and COM focus isolation");
  }
 }
}
