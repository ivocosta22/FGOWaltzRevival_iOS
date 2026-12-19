using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class InvisibleGraphic : Graphic
	{
		// A raycast target that draws nothing. The vertex helper is shared by every Graphic, so it must be
		// cleared here, or this draws the previous Graphic's quads untextured (white boxes).
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
		}
	}
}
