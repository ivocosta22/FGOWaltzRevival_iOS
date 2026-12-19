using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OneLine;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;

namespace Dress.Scenes.Dance
{
	[CreateAssetMenu]
	public class DanceAnimSetting : ScriptableObject
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<DanceAnimSetting> _003C_003Et__builder;

			public int songId;

			public bool isAltria;

			private DanceAnimSetting _003CanimSettingData_003E5__2;

			private UniTask<DanceAnimSetting>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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
		public AutoIdleSetting autoIdleSetting;

		[Separator]
		[SerializeField]
		public TimelineAsset timeline;

		[SerializeField]
		public DanceHeadPositionList headPositionList;

		[SerializeField]
		public AnimationClip tensionUpSceneFacial;

		public static UniTask<DanceAnimSetting> Load(int songId, bool isAltria)
		{
			return default(UniTask<DanceAnimSetting>);
		}
	}
}
