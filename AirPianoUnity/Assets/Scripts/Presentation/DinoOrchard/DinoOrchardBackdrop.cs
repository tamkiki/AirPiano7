using UnityEngine;
using UnityEngine.UI;
namespace DesertBloom {
 [RequireComponent(typeof(CanvasRenderer))]
 public sealed class DinoOrchardBackdrop:MaskableGraphic {
  DinoOrchardView owner;
  public int RebuildCount {get;private set;}
  public void Initialize(DinoOrchardView view){owner=view;raycastTarget=false;SetVerticesDirty();}
  protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();if(owner!=null){owner.PopulateScenery(vh);RebuildCount++;}}
 }
}
