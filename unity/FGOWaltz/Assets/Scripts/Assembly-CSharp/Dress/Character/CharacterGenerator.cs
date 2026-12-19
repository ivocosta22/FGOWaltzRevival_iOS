using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Core.Sound;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Character
{
	public static class CharacterGenerator
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInstantiateAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ActorController> _003C_003Et__builder;

			public string actorId;

			public bool homeMode;

			public GameObject shadowReceiver;

			public CancellationToken token;

			private List<GameObject> _003CreferencedResources_003E5__2;

			private string _003CcharaId_003E5__3;

			private GameObject _003Cmodel_003E5__4;

			private CharacterGlobalSetting _003CglobalSetting_003E5__5;

			private EyeBlinking _003CeyeBlinking_003E5__6;

			private EyeLookAt _003CeyeLookAt_003E5__7;

			private EyeShaking _003CeyeShaking_003E5__8;

			private CharacterSetting _003Csetting_003E5__9;

			private ActorController _003Cactor_003E5__10;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private UniTask<CharacterGlobalSetting>.Awaiter _003C_003Eu__2;

			private UniTask<CharacterSetting>.Awaiter _003C_003Eu__3;

			private UniTask<VoiceSettingInstance>.Awaiter _003C_003Eu__4;

			private UniTask<int>.Awaiter _003C_003Eu__5;

			private UniTask.Awaiter _003C_003Eu__6;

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

		private static VoiceSettingInstance voiceSetting;

		public static void DisposeSetting()
		{
		}

		public static UniTask<ActorController> InstantiateAsync(string actorId, string mapId, GameObject shadowReceiver, CancellationToken token, bool homeMode = false)
		{
			return default(UniTask<ActorController>);
		}

		private static void AttachEyeComponents(GameObject generatedModel, CharacterGlobalSetting globalSetting, bool homeMode, out EyeBlinking eyeBlinking, out EyeLookAt eyeLookAt, out EyeShaking eyeShaking)
		{
			eyeBlinking = null;
			eyeLookAt = null;
			eyeShaking = null;
		}

		private static FootTwistAdjster AttachFootTwistAdjuster(GameObject generatedModel, CharacterSetting setting)
		{
			return null;
		}

		private static void SetSwingObjectEnabled(GameObject generatedModel, bool enabled)
		{
		}

		private static BoneWeight RecalculateIndexes(BoneWeight bw, Dictionary<string, int> boneDic, Transform[] meshBones)
		{
			return default(BoneWeight);
		}
	}
}
