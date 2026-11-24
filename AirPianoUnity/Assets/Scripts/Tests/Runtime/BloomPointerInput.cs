using UnityEngine;
using UnityEngine.EventSystems;
namespace DesertBloom {
    // Verification feeds mouse transitions through Unity's normal input module.
    public sealed class BloomPointerInput : BaseInput {
        public Vector2 Position;
        public bool Down,Up,Held;
        public override bool mousePresent=>true;
        public override Vector2 mousePosition=>Position;
        public override bool GetMouseButtonDown(int button)=>button==0 && Down;
        public override bool GetMouseButtonUp(int button)=>button==0 && Up;
        public override bool GetMouseButton(int button)=>button==0 && Held;
        public override float GetAxisRaw(string axis)=>0;
        public override bool GetButtonDown(string button)=>false;
        public override int touchCount=>0;
    }
}
