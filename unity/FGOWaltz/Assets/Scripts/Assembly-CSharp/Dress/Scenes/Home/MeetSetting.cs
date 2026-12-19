using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Sound;
using Dress.Scenes.Dance;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Home
{
	[CreateAssetMenu]
	public class MeetSetting : ScriptableObject
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<MeetSetting> _003C_003Et__builder;

			public int id;

			private UniTask<MeetSetting>.Awaiter _003C_003Eu__1;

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
		public string label;

		[SerializeField]
		public AnimatorOverrideController characterAnimator;

		[SerializeField]
		public AnimatorOverrideController cameraAnimator;

		[SerializeField]
		public VoiceConstants voiceId;

		[SerializeField]
		public int voicePlayFrame;

		[SerializeField]
		public DanceHeadPositionList headDataList;

		[SerializeField]
		public MeetParts parts;

		public static UniTask<MeetSetting> Load(int id)
		{
			return default(UniTask<MeetSetting>);
		}
	}
}
