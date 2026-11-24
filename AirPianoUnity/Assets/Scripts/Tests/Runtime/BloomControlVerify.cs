using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace DesertBloom {
    public static class BloomControlVerify {
        static void Check(bool ok,string message){if(!ok){Application.Quit(2);throw new Exception("BLOOM_CONTROL_FAIL "+message);}Debug.Log("BLOOM_CONTROL_CHECK "+message);}
        static Vector2 Point(BloomApp app,Component control,float x=.5f){var r=(RectTransform)control.transform;return RectTransformUtility.WorldToScreenPoint(app.UI.Canvas.worldCamera,r.TransformPoint(new Vector2(Mathf.Lerp(r.rect.xMin,r.rect.xMax,x),r.rect.center.y)));}
        static bool BackgroundPointer=>Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-bloomBackgroundPointer");
        static PointerEventData Pointer(BloomApp app,BloomPointerInput input,Component control,float fraction=.5f){input.Position=Point(app,control,fraction);input.Down=input.Up=input.Held=false;var data=new PointerEventData(EventSystem.current){position=input.Position,button=PointerEventData.InputButton.Left,clickCount=1};var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);if(hits.Count>0)data.pointerCurrentRaycast=data.pointerPressRaycast=hits[0];return data;}
        public static IEnumerator Click(BloomApp app,BloomPointerInput pointer,Component control) {
            if(BackgroundPointer){
                var data=Pointer(app,pointer,control);var target=data.pointerCurrentRaycast.gameObject;
                if(target!=null){var root=ExecuteEvents.GetEventHandler<IPointerClickHandler>(target);if(EventSystem.current.currentSelectedGameObject!=root)EventSystem.current.SetSelectedGameObject(null,data);var pressed=ExecuteEvents.ExecuteHierarchy(target,data,ExecuteEvents.pointerDownHandler);if(pressed==null)pressed=root;data.pointerPress=pressed;data.eligibleForClick=true;ExecuteEvents.Execute(pressed,data,ExecuteEvents.pointerUpHandler);
                    var after=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(data,after);if(after.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(after[0].gameObject)==root)ExecuteEvents.Execute(root,data,ExecuteEvents.pointerClickHandler);
                }yield return null;yield return null;yield break;
            }
            if(BloomNativeMouse.Enabled){
                EventSystem.current.GetComponent<StandaloneInputModule>().inputOverride=null;
                BloomNativeMouse.Move(Point(app,control));yield return new WaitForSeconds(.06f);
                BloomNativeMouse.Down();try{yield return new WaitForSeconds(.07f);}finally{BloomNativeMouse.Up();}
                yield return new WaitForSeconds(.07f);yield break;
            }
            pointer.Position=Point(app,control);pointer.Down=pointer.Up=pointer.Held=false;yield return null;yield return null;
            pointer.Down=pointer.Held=true;yield return null;pointer.Down=pointer.Held=false;pointer.Up=true;yield return null;pointer.Up=false;yield return null;
        }
        public static IEnumerator Drag(BloomApp app,BloomPointerInput pointer,Slider slider,float to) {
            if(BackgroundPointer){
                var data=Pointer(app,pointer,slider,.1f);var target=data.pointerCurrentRaycast.gameObject;if(target!=null){EventSystem.current.SetSelectedGameObject(null,data);ExecuteEvents.ExecuteHierarchy(target,data,ExecuteEvents.pointerDownHandler);ExecuteEvents.ExecuteHierarchy(target,data,ExecuteEvents.initializePotentialDrag);yield return null;data.position=Point(app,slider,to);pointer.Position=data.position;data.dragging=true;ExecuteEvents.ExecuteHierarchy(target,data,ExecuteEvents.dragHandler);ExecuteEvents.ExecuteHierarchy(target,data,ExecuteEvents.pointerUpHandler);}yield return null;yield return null;yield break;
            }
            if(BloomNativeMouse.Enabled){
                EventSystem.current.GetComponent<StandaloneInputModule>().inputOverride=null;
                BloomNativeMouse.Move(Point(app,slider,.1f));yield return new WaitForSeconds(.06f);BloomNativeMouse.Down();
                try{yield return new WaitForSeconds(.06f);BloomNativeMouse.Move(Point(app,slider,to));yield return new WaitForSeconds(.09f);}finally{BloomNativeMouse.Up();}
                yield return new WaitForSeconds(.06f);yield break;
            }
            pointer.Position=Point(app,slider,.1f);yield return null;pointer.Down=pointer.Held=true;yield return null;pointer.Down=false;
            pointer.Position=Point(app,slider,to);yield return null;yield return null;pointer.Held=false;pointer.Up=true;yield return null;pointer.Up=false;yield return null;
        }
        public static IEnumerator Run(BloomApp app,string folder) {yield return BloomAllControlsVerify.Run(app,folder);}
    }
}
