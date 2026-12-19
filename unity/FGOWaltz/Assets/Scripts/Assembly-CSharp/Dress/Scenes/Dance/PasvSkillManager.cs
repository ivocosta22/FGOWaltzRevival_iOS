using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.Common;
using Dress.Core.Input;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Effects;
using Dress.Scenes.Dance.Model;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	public class PasvSkillManager
	{
		public class PasvStack
		{
			public PasvSkillSetting Setting;

			public PasvSkillOverrideSetting OverrideSetting;

			public int StartFrame;

			public int Frame;

			public int EffectEndFrame;

			public int TrickEffectEndFrame;

			public bool TrickEffectActive;

			public bool Active;

			public bool EffectActive;

			public bool ActiveWait;

			public float Value
			{
				get
				{
					return 0f;
				}
			}

			private Beat Beat
			{
				get
				{
					return null;
				}
			}

			public int RechargeCombo
			{
				get
				{
					return 0;
				}
			}

			public PasvStack(DanceSetting danceSetting, PasvSkillSetting skillSetting, PasvSkillOverrideSetting overrideSetting, int startFrame, bool activeWait)
			{
			}

			public void ReActive(int startFrame)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PasvSkillManager _003C_003E4__this;

			public FrameProvider frameProvider;

			public DanceSceneParameter parameter;

			public DanceSetting setting;

			public ReactiveProperty<ActorController> actor;

			public List<ActorController> actors;

			private Dictionary<int, PasvSkillSetting>.ValueCollection.Enumerator _003C_003E7__wrap1;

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
		private struct _003CEffectInitialize_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PasvSkillManager _003C_003E4__this;

			public PasvSkillSetting setting;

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

		private const string pasvSkillSettingPath = "Dress/PasvSkill/PasvSkillSetting{0}";

		private Dictionary<int, PasvSkillSetting> pasvSkillSettingDic;

		private Dictionary<int, PasvSkillOverrideSetting> pasvSkillOverrideSettingDic;

		private List<PasvStack> pasvStacks;

		private float tensionUpPercent;

		private float perfectUpPercent;

		private Dictionary<int, PasvSkillEffectParentController> effectCtrs;

		private Dictionary<string, Transform> attacheTargets;

		private ReactiveProperty<ActorController> currentActor;

		private List<ActorController> actors;

		private ActorController nowActor;

		private int nowActorIndex;

		private FrameProvider frameProvider;

		private DanceSceneParameter parameter;

		private DanceSetting setting;

		private bool pause;

		private bool pasvPause;

		private int pauseFrame;

		private int pauseTmpFrame;

		private int checkNowFrame;

		private InputDirection trickLastDirection;

		private int trickInputCount;

		private PasvSkillTrickEffectManager trickEffectManager;

		public void SetTrickEffectManager(PasvSkillTrickEffectManager manager)
		{
		}

		public UniTask Initialize(FrameProvider frameProvider, ReactiveProperty<ActorController> actor, List<ActorController> actors, DanceSceneParameter parameter, DanceSetting setting)
		{
			return default(UniTask);
		}

		private void UpdateNowActorIndex()
		{
		}

		private int[] PickupPasvIds(ReactiveProperty<ActorController> actor, List<ActorController> actors)
		{
			return null;
		}

		private UniTask EffectInitialize(PasvSkillSetting setting)
		{
			return default(UniTask);
		}

		private void AttacheTargetInitialize()
		{
		}

		private void GetTargetTrans(List<string> targetNames)
		{
		}

		private void PasvSkillUpdate(int frame)
		{
		}

		public PasvSkillSetting GetPasvSkillSetting(int pasvId)
		{
			return null;
		}

		public PasvStack PasvSkillActivation(int pasvId, bool activeWait = false)
		{
			return null;
		}

		public void PasvSkillReActive()
		{
		}

		private void Active(PasvStack stack)
		{
		}

		private void CheckTrickEffectHide()
		{
		}

		public float GetPercent(PasvSkillSetting.PasvSkillType pasvType)
		{
			return 0f;
		}

		public List<PasvSkillSetting.PasvSkillType> GetActiveList()
		{
			return null;
		}

		public PasvSkillSetting.PasvSkillType GetLastActivePasvSkill()
		{
			return PasvSkillSetting.PasvSkillType.NONE;
		}

		public void LateUpdatePasvSkillEffect()
		{
		}

		public bool IsPause()
		{
			return false;
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void PasvPause()
		{
		}

		public void PasvResume()
		{
		}

		public bool CheckTrickActive(InputDirection direction, out int count, out bool isActive)
		{
			count = default(int);
			isActive = default(bool);
			return false;
		}

		public bool CheckOnlyTrickActive(InputDirection direction, out int count, out bool isActive)
		{
			count = default(int);
			isActive = default(bool);
			return false;
		}
	}
}
