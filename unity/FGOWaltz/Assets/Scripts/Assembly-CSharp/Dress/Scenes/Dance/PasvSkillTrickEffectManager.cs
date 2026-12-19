using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.Common;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Effects;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	public class PasvSkillTrickEffectManager : MonoBehaviour
	{
		private class PasvSkillEffectParentControllerSet
		{
			public bool IsShow;

			public PasvSkillEffectParentController effectParentController;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PasvSkillTrickEffectManager _003C_003E4__this;

			public PasvSkillManager pasvSkillManager;

			public FrameProvider frameProvider;

			public ReactiveProperty<ActorController> actor;

			public List<ActorController> actors;

			private PasvSkillTrickEffectSetting.PasvEffectLevelSet[] _003ClevelEffectSetting_003E5__2;

			private int _003Ci_003E5__3;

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
		private struct _003CEffectInitialize_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PasvSkillTrickEffectManager _003C_003E4__this;

			public PasvSkillTrickEffectSetting.PasvEffectLevelSet levelSet;

			private List<string> _003CfollowTargetNames_003E5__2;

			private List<PasvSkillEffectController> _003Cctrs_003E5__3;

			private int _003Ci_003E5__4;

			private string _003CattacheTargetName_003E5__5;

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

		[SerializeField]
		private PasvSkillTrickEffectSetting effectSetting;

		private PasvSkillManager pasvSkillManager;

		private FrameProvider frameProvider;

		private ReactiveProperty<ActorController> currentActor;

		private List<ActorController> actors;

		private ActorController nowActor;

		private PasvSkillEffectParentControllerSet[] effectCtrsList;

		private Dictionary<string, Transform> attacheTargets;

		private int nowActorIndex;

		private bool pause;

		private int effectLevel;

		private object effectLeveObj;

		public UniTask Initialize(PasvSkillManager pasvSkillManager, FrameProvider frameProvider, ReactiveProperty<ActorController> actor, List<ActorController> actors, DanceSceneParameter parameter, DanceSetting setting)
		{
			return default(UniTask);
		}

		private void UpdateNowActorIndex()
		{
		}

		private void AttacheTargetInitialize()
		{
		}

		private void GetTargetTrans(List<string> targetNames)
		{
		}

		private UniTask EffectInitialize(PasvSkillTrickEffectSetting.PasvEffectLevelSet levelSet)
		{
			return default(UniTask);
		}

		public void ShowEffect()
		{
		}

		public void HideEffect()
		{
		}

		public float GetDestroyTime(int level)
		{
			return 0f;
		}

		public void LateUpdatePasvSkillEffect()
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}
	}
}
