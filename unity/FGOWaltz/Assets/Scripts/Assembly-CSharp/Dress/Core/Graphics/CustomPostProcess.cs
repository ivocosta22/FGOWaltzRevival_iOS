using OneLine;
using UnityEngine;

namespace Dress.Core.Graphics
{
	public class CustomPostProcess : MonoBehaviour
	{
		[Separator]
		[SerializeField]
		private bool dofEnabled;

		[SerializeField]
		public float DofIntensity;

		[SerializeField]
		public float DofTargetLength;

		[SerializeField]
		public float DofNearMinLength;

		[SerializeField]
		public float DofNearMaxLength;

		[SerializeField]
		public float DofFarMinLength;

		[SerializeField]
		public float DofFarMaxLength;

		[SerializeField]
		private Material dofMaterial;

		[SerializeField]
		private Material dofBlurMaterial;

		[Separator]
		[SerializeField]
		private bool bloomEnabled;

		[SerializeField]
		public float BloomThreshold;

		[SerializeField]
		public float BloomIntensity;

		[SerializeField]
		public float BloomBlurSize;

		[SerializeField]
		public int BloomBlurIterations;

		[SerializeField]
		private Material bloomMaterial;

		[Separator]
		[SerializeField]
		private bool captureEnabled;

		[SerializeField]
		private CustomPostProcess prevPP;

		[Separator]
		[SerializeField]
		private bool sdrConvertEnabled;

		[SerializeField]
		private Material sdrConvertMaterial;

		private RenderTexture[] dofWorkMipmap;

		private string[] dofWorkMipmapName;

		public bool DofEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool BloomEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public RenderTexture CaptureColorTexture { get; private set; }

		public bool CaptureEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private bool PostProcessEnabled()
		{
			return false;
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
		}

		private void RenderDof(RenderTexture source, RenderTexture destination)
		{
		}

		private void RenderBloom(RenderTexture source, RenderTexture destination)
		{
		}

		private void RenderSDRConvert(RenderTexture source, RenderTexture destination)
		{
		}
	}
}
