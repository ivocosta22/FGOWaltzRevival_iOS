using UnityEngine;

namespace Dress.Scenes.DanceProgram
{
	public class AnimationEffectPlayer : MonoBehaviour
	{
		[SerializeField]
		private Animator animator;

		public AnimatorStateInfo currentAnimatorStateInfo
		{
			get
			{
				return default(AnimatorStateInfo);
			}
		}

		public void PlaySynchronous(AnimationEffectPlayer sibling)
		{
		}
	}
}
