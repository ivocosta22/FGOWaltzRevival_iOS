using UnityEngine;

namespace Dress.Core.Graphics.ScreenEffect
{
	public class ScreenEffectCrossFade : MonoBehaviour
	{
		private enum State
		{
			NONE = 0,
			START = 1
		}

		[SerializeField]
		private AnimationCurve blurCurve;

		[SerializeField]
		private AnimationCurve fadeCurve;

		[SerializeField]
		private float intensity;

		[SerializeField]
		private Material blurMaterial;

		[SerializeField]
		private Material fadeMaterial;

		private State state;

		private int nowFrame;

		private int startFrame;

		private int endFrame;

		private int durationFrame;

		private int pauseStartFrame;

		private int pauseFrame;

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

		public void StartCrossFade(int durationFrame)
		{
		}

		public bool IsCaptureing()
		{
			return false;
		}

		public bool IsFadeing()
		{
			return false;
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}
	}
}
