using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core;
using Dress.Core.Common;
using Dress.Core.Sound;
using MagicaCloth;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Character
{
	public class ActorController : MonoBehaviour
	{
		public enum State
		{
			Idle = 0,
			DanceStart = 1,
			DanceStartWait = 2,
			Dancing = 3,
			MeetStartWait = 4,
			Meet = 5,
			ReactionStartWait = 6,
			Reaction = 7
		}

		public enum BlendShapeFaceType
		{
			VoiceFacial = 0,
			VoiceLip = 1
		}

		private static class AnimatorHash
		{
			public static readonly int Idle;

			public static readonly int LoopExit;

			public static readonly int DanceOp;

			public static readonly int DanceOpToPlay;

			public static readonly int DanceOpeningLoop;

			public static readonly int Meet;
		}

		private class PauseBackup
		{
			public bool eyeLookAt;

			public bool lookAtIK;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__46 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ActorController _003C_003E4__this;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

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
		private struct _003CPlayVoiceWithPlayingCheck_003Ed__56 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Func<bool>> _003C_003Et__builder;

			public ActorController _003C_003E4__this;

			public VoiceConstants[] ids;

			private UniTask<Func<bool>>.Awaiter _003C_003Eu__1;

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
		private struct _003CPlayVoiceWithPlayingCheck_003Ed__57 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Func<bool>> _003C_003Et__builder;

			public ActorController _003C_003E4__this;

			public VoiceConstants id;

			private VoiceSetting.VoiceSettingData _003CvoiceData_003E5__2;

			private UniTask<Func<bool>>.Awaiter _003C_003Eu__1;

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

		private State state;

		public IReadOnlyCollection<GameObject> referencedResources;

		private Animator animator;

		private int animatorFaceLayer;

		private SkinnedMeshRenderer blendShape;

		private int reactionHash;

		public EyeLookAt eyeLookAt;

		public EyeBlinking eyeBlinking;

		public EyeShaking eyeShaking;

		private Dictionary<BlendShapeFaceType, BlendShapeFace> blendShapeFaces;

		private float[] blendShapeWeights;

		private Subject<Unit> onAnimationReadySubject;

		public CharacterGlobalSetting globalSetting;

		public CharacterSetting setting;

		public VoiceSettingInstance voiceSetting;

		public GameObject lightObject;

		private CameraWorker cameraWorker;

		private bool pause;

		private PauseBackup pauseBackup;

		private int skipSwingSetFrame;

		private int skipSwingFrameCount;

		private Dictionary<BaseCloth, bool> skipSwingComponents;

		private Dictionary<BaseCloth, bool> stopSwingComponents;

		public FrameSubscriber frameSubscriber;

		public int SlotIndex;

		private int faceLayerIndex;

		public FootTwistAdjster footTwistAdjuster;

		public IObservable<Unit> OnAnimationReady
		{
			get
			{
				return null;
			}
		}

		public bool IsVoicePaused { get; private set; }

		public Transform RootTransform { get; private set; }

		public Transform HeadTransform { get; private set; }

		public State GetState()
		{
			return State.Idle;
		}

		public UniTask Initialize()
		{
			return default(UniTask);
		}

		public void InitializeChangeMeshLayer(string name, string layer)
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		public void ResetBlendShape()
		{
		}

		private void LateUpdate()
		{
		}

		public void ReplaceAnimatorController(AnimatorOverrideController replace)
		{
		}

		public void PlayAnimation(AnimationType animType, int no = 0)
		{
		}

		public int GetCurrentAnimationFrame()
		{
			return 0;
		}

		public AutoIdle SetAutoIdleFromAsset(int songId, AutoIdleSetting autoIdleSttting)
		{
			return null;
		}

		public UniTask<Func<bool>> PlayVoiceWithPlayingCheck(params VoiceConstants[] ids)
		{
			return default(UniTask<Func<bool>>);
		}

		public UniTask<Func<bool>> PlayVoiceWithPlayingCheck(VoiceConstants id)
		{
			return default(UniTask<Func<bool>>);
		}

		public void PlayLipAnimEndFrame(VoiceConstants id)
		{
		}

		public void PlayVoice(VoiceConstants id)
		{
		}

		public void StopVoice()
		{
		}

		public void PauseVoice()
		{
		}

		public void ResumeVoice()
		{
		}

		public void PlayReactionVoice()
		{
		}

		public Transform GetBodyPartsTransform(HumanBodyBones parts)
		{
			return null;
		}

		public Transform GetHeadTransform()
		{
			return null;
		}

		public void LookAtTarget(Transform target)
		{
		}

		public void SetDofTarget()
		{
		}

		public void PlayFacialBlendShape(BlendShapeFaceType type, AnimationClip anim, float startTime = 0f, float endTime = 0f, bool locked = false)
		{
		}

		public void StopFacialBlendShape(BlendShapeFaceType type)
		{
		}

		public void SetFacialBlendShapeMask(BlendShapeFaceType type, bool facial, bool lip)
		{
		}

		public void SetFacialBlendShape(ShapeIndex index, float weight)
		{
		}

		public void ResetFacialBlendShape()
		{
		}

		public void LookAtActive(bool isActive, float time = 0f)
		{
		}

		public void SetPause(bool pause, bool skipCloth)
		{
		}

		public void PauseAnimator(bool pause)
		{
		}

		public void SetSkipSwing(int skipFrame = 1)
		{
		}

		public GameObject GetSuppressionHairObject()
		{
			return null;
		}

		public void StopHairSwingObject()
		{
		}

		public void StartHairSwingObject()
		{
		}

		public void ResetCloth()
		{
		}
	}
}
