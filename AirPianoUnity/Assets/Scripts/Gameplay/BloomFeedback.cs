using System;

namespace DesertBloom
{
    public enum BloomKeyState { Idle,Target,Correct,Wrong,Miss,Played }
    public sealed class BloomFeedback
    {
        readonly BloomKeyState[] states=new BloomKeyState[7];
        readonly double[] until=new double[7],since=new double[7];
        public BloomJudgment Judgment {get;private set;}
        public int Actual {get;private set;}=-1;
        public int Expected {get;private set;}=-1;
        public double BannerUntil {get;private set;}
        public bool BannerActive(double now)=>now<BannerUntil;
        public bool FeedbackActive(double now)=>now<BannerUntil;
        public void Clear(){Array.Clear(until,0,7);Judgment=BloomJudgment.None;BannerUntil=0;Actual=Expected=-1;}
        public void Apply(BloomJudgment judgment,int actual,int expected,double now) {
            if(judgment==BloomJudgment.Ready || judgment==BloomJudgment.Travel || judgment==BloomJudgment.None)return;
            Array.Clear(until,0,7);
            Judgment=judgment;Actual=actual;Expected=expected;BannerUntil=now+.35;
            int note=judgment==BloomJudgment.Miss?expected:actual;if(note<0 || note>6)return;
            states[note]=judgment==BloomJudgment.Wrong?BloomKeyState.Wrong:judgment==BloomJudgment.Miss?BloomKeyState.Miss:BloomKeyState.Correct;
            since[note]=now;until[note]=BannerUntil;
        }
        public void Played(int note,double now){if(note<0 || note>6 || until[note]>now && states[note]!=BloomKeyState.Played)return;states[note]=BloomKeyState.Played;since[note]=now;until[note]=now+.22;}
        public BloomKeyState State(int note,int target,double now) {
            if(FeedbackActive(now))return until[note]>now?states[note]:BloomKeyState.Idle;
            if(until[note]>now) {
                // A repeated target acknowledges the hit, then cues the next gesture before its beat.
                if(states[note]==BloomKeyState.Correct && note==target && now-since[note]>=.35)return BloomKeyState.Target;
                return states[note];
            }
            return note==target?BloomKeyState.Target:BloomKeyState.Idle;
        }
    }
}
