using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace DesertBloom {
    public static class BloomPitchVerify {
        public static IEnumerator Run(BloomApp app,string folder) {
            var capture=app.Audio.gameObject.AddComponent<BloomAudioCapture>();app.UseOriginalSound();app.NewTake();
            string output=Path.Combine(folder,"Pitch","Output");Directory.CreateDirectory(output);
            foreach(BloomInstrument instrument in Enum.GetValues(typeof(BloomInstrument)))foreach(int pitch in new[]{-12,0,4,9,12,16,26}) {
                app.Audio.Silence();capture.Begin();app.Audio.ToneAt(pitch,false,AudioSettings.dspTime+.06,.75f,0,1.35f,false,instrument);
                yield return new WaitForSeconds(1.52f);int count=capture.Save(Path.Combine(output,instrument+"_"+pitch+".wav"));
                if(count<48000)throw new Exception("Pitch output capture is incomplete");
                Debug.Log("BLOOM_PITCH_CAPTURE "+instrument+" semitone="+pitch+" expected="+BloomData.Frequency(pitch));
            }
            app.Audio.Silence();Debug.Log("BLOOM_PITCH_CAPTURE_PASS 28 isolated real AudioListener tones / analyse with Tools/Audio/calibrate_pitch.py --outputs");
        }
    }
}
