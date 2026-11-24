using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
    public static class BloomClickVerify {
        static void Check(bool ok,string text){if(!ok){Application.Quit(2);throw new Exception("BLOOM_CLICK_FAIL "+text);}Debug.Log("BLOOM_CLICK_CHECK "+text);}
        public static IEnumerator Run(BloomApp app,string folder) {
            app.NewTake();app.Guide=false;app.SetInstrument(BloomInstrument.Piano);app.UseOriginalSound();
            var module=EventSystem.current.GetComponent<StandaloneInputModule>();var pointer=module.gameObject.AddComponent<BloomPointerInput>();module.inputOverride=pointer;module.forceModuleActive=true;
            try {
                // A held/animated key must retain its full original pointer target.
                for(int key=0;key<7;key++) {
                    var target=app.UI.PianoKeys[key];var hit=(RectTransform)target.transform;
                    var lower=RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,hit.TransformPoint(hit.rect.min));
                    var upper=RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,hit.TransformPoint(hit.rect.max));
                    // Use a real screen pixel inside the edge, including a letterboxed square window.
                    Vector2 corner=new Vector2(Mathf.Floor(upper.x)-1,Mathf.Ceil(lower.y)+1);
                    int count=app.RecordedCount;
                    pointer.Position=corner;pointer.Down=pointer.Up=pointer.Held=false;yield return null;yield return null;
                    for(int repeat=0;repeat<3;repeat++) {
                        pointer.Down=pointer.Held=true;yield return null;pointer.Down=false;
                        pointer.Held=false;pointer.Up=true;yield return null;pointer.Up=false;
                    }
                    Check(app.RecordedCount==count+3,"key "+(key+1)+" accepts three rapid clicks at its original lower-right edge / received="+(app.RecordedCount-count));
                    yield return new WaitForSeconds(.15f);
                }
                var button=app.UI.PianoKeys[0];var hitRect=(RectTransform)button.transform;var rect=(RectTransform)button.transform.Find("Key face");
                pointer.Position=RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,hitRect.TransformPoint(hitRect.rect.center));yield return null;yield return null;
                int recorded=app.RecordedCount,voices=app.Audio.MelodyPlayed;double pressed=AudioSettings.dspTime;
                pointer.Down=pointer.Held=true;yield return null;pointer.Down=false;
                Check(app.RecordedCount==recorded+1 && app.Audio.MelodyPlayed==voices+1,"mouse-down schedules exactly one note before release");
                Check(rect.localScale.x<.99f,"key immediately depresses");yield return new WaitForSeconds(.25f);
                Check(hitRect.localScale==Vector3.one,"pointer target retains full size while artwork is depressed");
                Check(app.RecordedCount==recorded+1 && rect.localScale.x<.99f,"holding the mouse does not repeat the note");
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,"click-held.png"));
                pointer.Held=false;pointer.Up=true;yield return null;
                double releaseDeadline=Time.realtimeSinceStartupAsDouble+.5;var keyInput=button.GetComponent<BloomPianoKeyInput>();
                while(keyInput.Held && Time.realtimeSinceStartupAsDouble<releaseDeadline)yield return null;
                pointer.Up=false;Check(!keyInput.Held,"mouse-up is processed before measuring spring-back");yield return new WaitForSeconds(.2f);
                Check(app.RecordedCount==recorded+1,"release produces no duplicate note");
                Check(rect.localScale.x>.999f,"key springs back after processed release / scale="+rect.localScale.x);
                var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();capture.Begin();int start=app.RecordedCount;
                for(int i=0;i<8;i++)yield return BloomControlVerify.Click(app,pointer,button);
                Check(app.RecordedCount==start+8,"eight rapid pointer clicks record exactly eight notes");yield return new WaitForSeconds(.2f);capture.Save(Path.Combine(folder,"Audio","click-repeats.wav"));
                int before=app.RecordedCount;yield return BloomControlVerify.Click(app,pointer,app.UI.BrowseSongsButton);yield return BloomControlVerify.Click(app,pointer,button);
                Check(app.UI.LibraryVisible && app.RecordedCount==before,"song modal blocks clicks through to the keyboard");app.UI.DismissMenus();
                for(int song=0;song<BloomSongs.All.Length;song++) {
                    if(BloomCatalog.MainRank(BloomSongs.All[song])==0)continue;
                    app.SelectSong(song);app.NewTake();app.Guide=true;
                    for(int key=0;key<7;key++) {
                        int count=app.RecordedCount,played=app.Audio.MelodyPlayed;
                        Check(app.KeyLabel(key)!="--","all keys show playable pitches in "+app.SelectedSong.Title);
                        yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);
                        Check(app.RecordedCount==count+1 && app.Audio.MelodyPlayed==played+1,"guided "+app.SelectedSong.Title+" key "+(key+1)+" sounds exactly once, including non-score zones");
                    }
                }
                app.SelectSong(Array.FindIndex(BloomSongs.All,s=>s.Id=="happy-birthday"));
                for(int key=0;key<7;key++) {
                    app.Challenge.StartRun();app.Challenge.Engine.Start(app.Challenge.Chart,AudioSettings.dspTime-3);
                    int played=app.Audio.MelodyPlayed;
                    yield return BloomControlVerify.Click(app,pointer,app.UI.PianoKeys[key]);
                    Check(app.RecordedCount==1 && app.Audio.MelodyPlayed==played+1,"active challenge accepts key "+(key+1)+" with correct/wrong feedback");
                    app.Challenge.Cancel();
                }
                app.NewTake();Debug.Log("BLOOM_CLICK_PASS press-to-sound / held key / release dedup / rapid repeats / spring-back / modal blocking");
            } finally {module.inputOverride=null;UnityEngine.Object.Destroy(pointer);}
        }
    }
}
