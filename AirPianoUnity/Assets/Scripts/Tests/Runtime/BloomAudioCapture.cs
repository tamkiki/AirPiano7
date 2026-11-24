using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DesertBloom
{
    // Verification-only tap on the actual AudioListener mix; no synthesis or audio-thread file I/O.
    public sealed class BloomAudioCapture : MonoBehaviour
    {
        readonly object gate=new object();
        List<float> samples;
        bool active;
        int channels,rate;
        public void Begin() {lock(gate){rate=AudioSettings.outputSampleRate;channels=2;samples=new List<float>(rate*2*16);active=true;}}
        void OnAudioFilterRead(float[] data,int count) {lock(gate){if(!active)return;channels=count;samples.AddRange(data);}}
        public int Save(string path) {
            float[] data;int channelCount;lock(gate){active=false;data=samples.ToArray();channelCount=channels;}
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using(var stream=new BinaryWriter(File.Create(path))) {
                stream.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));stream.Write(36+data.Length*2);stream.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                stream.Write(16);stream.Write((short)1);stream.Write((short)channelCount);stream.Write(rate);stream.Write(rate*channelCount*2);stream.Write((short)(channelCount*2));stream.Write((short)16);
                stream.Write(System.Text.Encoding.ASCII.GetBytes("data"));stream.Write(data.Length*2);
                foreach(float value in data)stream.Write((short)Mathf.RoundToInt(Mathf.Clamp(value,-.999f,.999f)*32767));
            }
            return data.Length;
        }
    }
}
