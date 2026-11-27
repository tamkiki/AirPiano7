using System;
namespace DesertBloom {
    // Musical demonstration timing is independent of the hand-movement training budget.
    public sealed class BloomGuidancePhrase {
        public readonly int Bpm;
        public readonly double[] Onsets,Durations;
        public readonly double Duration;
        public BloomGuidancePhrase(BloomSong song){
            int[] tempi={104,108,108,72,96};Bpm=tempi[Math.Max(0,Math.Min(4,song.Level-1))];
            var original=BloomCatalog.Reference(song);double beat=60d/Bpm;
            Onsets=new double[song.Notes.Length];Durations=new double[Onsets.Length];
            for(int i=0;i<Onsets.Length;i++){
                double interval=original.Beats[i]*beat;
                if(i>0)Onsets[i]=Onsets[i-1]+original.Beats[i-1]*beat;
                double gate=original.Gates==null?interval*.92:original.Gates[i]*beat;
                Durations[i]=Math.Max(.06,Math.Min(interval*.94,gate));
            }
            Duration=Onsets[Onsets.Length-1]+Durations[Durations.Length-1];
        }
    }
}
