using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace DesertBloom {
    public sealed class BloomPianoKeyInput : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler {
        BloomApp app;int note;RectTransform rect;Vector2 rest;Image flash;float impulse,depression;bool gesture,held,released;Button button;
        public bool Held=>held;
        public void Initialize(BloomApp performance,int zone,Image highlight,RectTransform artwork){app=performance;note=zone;rect=artwork;rest=rect.anchoredPosition;flash=highlight;button=GetComponent<Button>();}
        public void ClickFallback(){if(!gesture)app.TriggerNote(note);}
        public void OnPointerDown(PointerEventData data){if(data.button!=PointerEventData.InputButton.Left || !button.IsInteractable())return;gesture=held=true;released=false;app.TriggerNote(note);}
        public void OnPointerUp(PointerEventData data){if(data.button!=PointerEventData.InputButton.Left)return;held=false;released=true;}
        public void OnPointerExit(PointerEventData data){held=false;}
        public void Pulse(){impulse=depression=1;Apply();}
        void Apply(){if(rect==null)return;rect.localScale=Vector3.one*(1-.035f*depression);rect.anchoredPosition=rest+Vector2.down*(2.2f*depression);if(flash!=null)flash.color=new Color(1,1,1,impulse*.10f);}
        void LateUpdate(){impulse=Mathf.MoveTowards(impulse,0,Time.unscaledDeltaTime*8);depression=Mathf.Lerp(depression,Mathf.Max(held?1:0,impulse),1-Mathf.Exp(-35*Time.unscaledDeltaTime));Apply();if(released){gesture=false;released=false;}}
        public void ResetInteraction(){gesture=held=released=false;impulse=depression=0;Apply();}
        void OnDisable(){ResetInteraction();}
        void OnApplicationFocus(bool focused){if(!focused)ResetInteraction();}
    }
}
