using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Core.Sound
{
	[CreateAssetMenu]
	public class VoiceSetting : ScriptableObject
	{
		public enum EndTimeType
		{
			VOICE = 0,
			FACIAL = 1,
			LIP = 2
		}

		[Serializable]
		public class VoiceSettingData
		{
			public VoiceConstants id;

			public SoundResourceType resourceType;

			public string path;

			public SePriorityGroup priorityGroup;

			public AnimationClip facialAnimationClip;

			public AnimationClip lipAnimationClip;

			public float voiceStartTime;

			public float facialForceEndTime;

			public float lipForceEndTime;

			public bool endFacialKeep;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<VoiceSettingInstance> _003C_003Et__builder;

			public string actorId;

			private VoiceSettingInstance _003Cret_003E5__2;

			private UniTask<VoiceSetting>.Awaiter _003C_003Eu__1;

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
		private string charaId;

		[SerializeField]
		public string[] BuiltInCpk;

		[SerializeField]
		public string[] Release0Cpk;

		[SerializeField]
		public string[] Release1Cpk;

		[SerializeField]
		public string[] Release2Cpk;

		[SerializeField]
		private VoiceSettingData[] list;

		public string CharaId
		{
			get
			{
				return null;
			}
		}

		public static UniTask<VoiceSettingInstance> Load(string actorId)
		{
			return default(UniTask<VoiceSettingInstance>);
		}

		public VoiceSettingData GetData(VoiceConstants id)
		{
			return null;
		}
	}
}
