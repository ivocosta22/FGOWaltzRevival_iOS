using UnityEngine;

namespace Dress.Character
{
	public class IKAttachController : MonoBehaviour
	{
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private AvatarIKGoal ikGoal;

		[SerializeField]
		private Transform target;

		public void Initialize(Animator animator)
		{
		}

		public void Attach(AvatarIKGoal ikGoal, Transform target)
		{
		}

		public void Detach()
		{
		}

		private void OnAnimatorIK(int layerIndex)
		{
		}
	}
}
