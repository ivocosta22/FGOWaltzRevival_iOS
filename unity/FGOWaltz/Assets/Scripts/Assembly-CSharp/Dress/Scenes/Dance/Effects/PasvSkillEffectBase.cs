using UnityEngine;

namespace Dress.Scenes.Dance.Effects
{
	public abstract class PasvSkillEffectBase
	{
		protected Transform transform;

		protected Vector3 defultLocalPos;

		protected Quaternion defultLocalRotation;

		public abstract void Play(Transform targetTrans);

		public abstract void Stop();

		public abstract void Pause();

		public abstract void Resume();

		public abstract void UpdatePer(float per);

		public virtual void LateUpdate(Transform targetTrans)
		{
		}
	}
}
