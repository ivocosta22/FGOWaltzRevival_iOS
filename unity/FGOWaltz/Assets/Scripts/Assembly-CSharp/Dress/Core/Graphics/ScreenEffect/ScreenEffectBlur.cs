using UnityEngine;

namespace Dress.Core.Graphics.ScreenEffect
{
	public class ScreenEffectBlur : MonoBehaviour
	{
		private enum State
		{
			NONE = 0,
			START = 1,
			STOP = 2,
			KEEP = 3
		}

		[SerializeField]
		private AnimationCurve curve;

		[SerializeField]
		private float intensity;

		[SerializeField]
		private Material material;

		private State state;

		private int nowFrame;

		private int startFrame;

		private int endFrame;

		private int durationFrame;

		private RenderTexture captureTexture;

		private RenderTexture blurTexture;

		private void Awake()
		{
		}

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
		}

		public void UpdateFrame(int nowFrame)
		{
		}

		public void StartBlur(int durationFrame)
		{
		}

		public void StopBlur(int durationFrame)
		{
		}

		public bool IsCaptureing()
		{
			return false;
		}

		public bool Actived()
		{
			return false;
		}
	}
}
