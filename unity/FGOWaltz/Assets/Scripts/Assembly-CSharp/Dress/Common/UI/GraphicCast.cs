using UnityEngine.UI;

namespace Dress.Common.UI
{
	public class GraphicCast : Graphic
	{
		// Raycast-only: clear the shared vertex helper (see InvisibleGraphic).
		protected override void OnPopulateMesh(VertexHelper helper)
		{
			helper.Clear();
		}
	}
}
