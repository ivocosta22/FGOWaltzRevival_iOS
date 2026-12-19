using UnityEngine;
using UnityEngine.Rendering;

namespace Dress.Core.Graphics
{
	public class RendererScaler : MonoBehaviour
	{
		public enum RenderScale
		{
			S12 = 12,
			S25 = 25,
			S50 = 50,
			S75 = 75,
			S100 = 100
		}

		public RenderScale scale;

		private Camera cam;

		private RenderTexture renderTex;

		private CommandBuffer commandBuffer;

		private void Start()
		{
		}

		public static void CreateRendererScaler()
		{
		}

		public void ChangeRenderSize()
		{
		}
	}
}
