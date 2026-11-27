using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DesertBloom
{
    public sealed partial class BloomUI
    {
        readonly TMP_Text[] keyStatus=new TMP_Text[7];
        readonly TMP_Text[] keyShortcuts=new TMP_Text[7];
        readonly Image[] keyIcons=new Image[7];
        Sprite correctIcon,wrongIcon,missIcon;
        static readonly Color GrayKey=Color.white,GoldKey=new Color(.96f,.76f,.36f,1),GreenKey=new Color(.15f,.62f,.47f,1),RedKey=new Color(.87f,.30f,.35f,1);
        public bool VerdictVisible => false;
        public string VerdictText => "";
        public Color KeyColor(int note)=>keys[note].color;
        int TargetNote() {
            if(app.Challenge.ResultsVisible || app.Replay)return -1;
            if(app.Challenge.Active)return app.Challenge.CueKey;
            if(GameModeSelected)return -1;
            if(app.DinoTheme && app.Dino!=null && !app.Dino.IdleCueReady)return -1;
            return app.Guide?app.SelectedSong.Notes[app.GuideStep]:-1;
        }
        public BloomKeyState KeyState(int note)=>app.Feedback.State(note,TargetNote(),app.Challenge.Active?app.Challenge.PresentationTime:AudioSettings.dspTime);
        void InitializeFeedbackUI() {
            correctIcon=MakeVerdictIcon(0);wrongIcon=MakeVerdictIcon(1);missIcon=MakeVerdictIcon(2);
            for(int i=0;i<7;i++){keyIcons[i].sprite=correctIcon;keyIcons[i].gameObject.SetActive(false);}
        }
        void RefreshKeyboard() {
            double now=app.Challenge.Active?app.Challenge.PresentationTime:AudioSettings.dspTime;int target=TargetNote();
            bool gameMode=app.Challenge.Engine.State!=BloomRunState.Idle;
            for(int i=0;i<7;i++) {
                var state=app.Feedback.State(i,target,now);Color c=GrayKey;
                float beatFlash=app.Challenge.Active?Mathf.Exp(-Mathf.Pow((float)((now-app.Challenge.Engine.Due)/.09),2)):.25f;
                if(state==BloomKeyState.Target)c=Color.Lerp(GoldKey,new Color(1,.96f,.70f,1),.15f+.75f*beatFlash);
                else if(state==BloomKeyState.Correct)c=GreenKey;
                else if(state==BloomKeyState.Wrong)c=RedKey;
                else if(state==BloomKeyState.Miss)c=new Color(.15f,.16f,.19f,1);
                else if(state==BloomKeyState.Played)c=new Color(.72f,.82f,.88f,1);
                bool preview=state==BloomKeyState.Idle && app.Challenge.Active && app.Challenge.PreviewKey==i;
                if(preview)c=new Color(.72f,.84f,.91f,1);
                keys[i].color=c;hints[i].enabled=state==BloomKeyState.Target || preview;
                if(state==BloomKeyState.Target || preview){
                    float progress=app.Challenge.Active?Mathf.Clamp01(1+(float)((now-app.Challenge.Engine.Due)/app.SelectedSong.GoodWindow)):1;
                    hints[i].rectTransform.sizeDelta=new Vector2(93*progress,4);
                    hints[i].color=preview?new Color(.28f,.58f,.73f,1):Color.Lerp(new Color(1,.83f,.36f,1),Color.white,beatFlash);
                }
                Color textColor=state==BloomKeyState.Wrong || state==BloomKeyState.Correct || state==BloomKeyState.Miss?Color.white:new Color(.10f,.15f,.20f,1);
                noteLabels[i].color=textColor;
                keyStatus[i].text="";
                keyShortcuts[i].color=textColor;
                bool icon=state==BloomKeyState.Correct || state==BloomKeyState.Wrong || state==BloomKeyState.Miss;
                keyIcons[i].gameObject.SetActive(icon);if(icon)keyIcons[i].sprite=state==BloomKeyState.Correct?correctIcon:state==BloomKeyState.Wrong?wrongIcon:missIcon;
                string name=(i+1).ToString();if(noteLabels[i].text!=name)noteLabels[i].text=name;
            }
        }
        static float DistanceToSegment(Vector2 p,Vector2 a,Vector2 b){float t=Mathf.Clamp01(Vector2.Dot(p-a,b-a)/(b-a).sqrMagnitude);return Vector2.Distance(p,Vector2.Lerp(a,b,t));}
        static Sprite MakeVerdictIcon(int type) {
            const int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++) {
                var p=new Vector2(x+.5f,y+.5f);float d;
                if(type==0)d=Mathf.Min(DistanceToSegment(p,new Vector2(24,62),new Vector2(51,36)),DistanceToSegment(p,new Vector2(51,36),new Vector2(105,96)));
                else if(type==1)d=Mathf.Min(DistanceToSegment(p,new Vector2(30,30),new Vector2(98,98)),DistanceToSegment(p,new Vector2(30,98),new Vector2(98,30)));
                else d=Mathf.Min(DistanceToSegment(p,new Vector2(64,50),new Vector2(64,100)),Vector2.Distance(p,new Vector2(64,28)));
                pixels[y*size+x]=new Color(1,1,1,Mathf.Clamp01(6.5f-d));
            }
            texture.SetPixels(pixels);texture.Apply();return Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),100);
        }
        static void DestroyIcon(Sprite icon){if(icon){Destroy(icon.texture);Destroy(icon);}}
    }
}
