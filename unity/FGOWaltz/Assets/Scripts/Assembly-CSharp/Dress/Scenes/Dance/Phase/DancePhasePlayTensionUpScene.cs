using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core;
using Dress.Core.Graphics;
using Dress.Core.Sound;
using Dress.Scenes.Dance.UI;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhasePlayTensionUpScene : MonoBehaviour, IDisposable
	{
		private enum State
		{
			IN_CAMERA_MOVE = 0,
			IN_CROSS_FADE = 1,
			PLAY_CAMERA_MOVE = 2,
			OUT_CAMERA_MOVE = 3,
			OUT_CROSS_FADE = 4,
			END = 5
		}

		[Serializable]
		public class EffectData
		{
			public string name;

			public DanceTensionUpSceneEffectSetting setting;

			private GameObject[] particleInstances;

			private GameObject[] lightInstances;

			private bool isShowParticle;

			private bool isShowLight;

			private int playLevel;

			public void Initialize(GameObject particleRootObject, GameObject lightRootObject)
			{
			}

			public void Release()
			{
			}

			public void ShowParticle(int playLevel)
			{
			}

			private void PlayParticle()
			{
			}

			public void ShowLight(bool show)
			{
			}

			public VoiceConstants GetVoiceId()
			{
				return VoiceConstants.NONE;
			}

			public VoiceConstants[] GetVoices()
			{
				return null;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DancePhasePlayTensionUpScene _003C_003E4__this;

			public DancePhasePlay phase;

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
		private EffectData[] effectTable;

		[SerializeField]
		private CameraWorker cameraWorker;

		[SerializeField]
		private DanceUICanvasController uiController;

		private const int endFrameBuf = 3;

		private DancePhasePlay phase;

		private State prevState;

		private State state;

		private int initFrame;

		private int stateFrame;

		private readonly int[] durationFrames;

		private int totalFrame;

		private int sceneLevel;

		private EffectData effectData;

		private CustomPostProcessSetting mainPPSettingBackup;

		private CustomPostProcessSetting mapPPSettingBackup;

		private bool stateFlag1;

		private GameObject particleRootObject;

		private GameObject lightRootObject;

		private Dictionary<int, float> voiceDelayDic;

		private VoiceConstants playVoiceId;

		private int playVoiceDelayFrame;

		private int playLevel;

		private VoiceConstants lastPlayVoiceId;

		private List<VoiceConstants> targetVoices;

		private Vector3 tmpPosition;

		private Quaternion tmpRotation;

		private Vector3 tmpScale;

		public UniTask Initialize(DancePhasePlay phase)
		{
			return default(UniTask);
		}

		public void Setup()
		{
		}

		public bool PlayLoop()
		{
			return false;
		}

		private VoiceConstants GetVoiceRand(VoiceConstants[] voices)
		{
			return VoiceConstants.NONE;
		}

		public void Dispose()
		{
		}

		public void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		private void GetNormalCamera(int level, int tension, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale, bool adjRoot)
		{
		}

		private void GetInCameraMove(float ratio, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale, bool adjRoot)
		{
		}

		private void GetOutCameraMove(float ratio, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale, bool adjRoot)
		{
		}

		private void SetPostProcessSetting()
		{
		}

		private void ResetPostProcessSetting()
		{
		}
	}
}
