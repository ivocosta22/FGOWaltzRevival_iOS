using Dress.Core.Common;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	public class DanceCameraController : MonoBehaviour
	{
		[SerializeField]
		private DanceCameraType type;

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private Transform locator;

		public FrameSubscriber frameSubscriber;

		public DanceCameraType Type
		{
			get
			{
				return DanceCameraType.NORMAL;
			}
		}

		public Animator Animator
		{
			get
			{
				return null;
			}
		}

		public Transform Locator
		{
			get
			{
				return null;
			}
		}

		private void Reset()
		{
		}

		public void SetActive(bool active)
		{
		}
	}
}
