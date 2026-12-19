using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using DG.Tweening;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.Dance.UI
{
	public class PasvSkillTelop : MonoBehaviour
	{
		public enum TelopType
		{
			TENTION = 0,
			PERFECT = 1
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CStartAnimation_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PasvSkillTelop _003C_003E4__this;

			public TelopType telopType;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CTimeWait_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PasvSkillTelop _003C_003E4__this;

			public CancellationToken cancellation_token;

			public float time;

			private float _003Ctimer_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private ParticleSystem particle;

		[SerializeField]
		private ParticleSystem.MinMaxGradient tantionColor;

		[SerializeField]
		private ParticleSystem.MinMaxGradient perfectColor;

		[SerializeField]
		private Image bgImage;

		[SerializeField]
		private Image tantionImage;

		[SerializeField]
		private Image perfectImage;

		private List<DOTweenAnimation> tweenAnimations;

		private int count;

		private bool isPause;

		private Vector3 particleDefaultPos;

		private void Awake()
		{
		}

		public void Stop()
		{
		}

		public void StartAnimation(TelopType telopType)
		{
		}

		private UniTask TimeWait(float time, CancellationToken cancellation_token)
		{
			return default(UniTask);
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void UIVisible(bool visible)
		{
		}
	}
}
