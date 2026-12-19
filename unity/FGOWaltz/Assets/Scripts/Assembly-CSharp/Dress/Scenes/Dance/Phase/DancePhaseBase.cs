using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Dress.Character;
using Dress.Map;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance.Phase
{
	public class DancePhaseBase : MonoBehaviour, IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
		private struct _003CPlay_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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

		protected CancellationToken cancellationToken;

		protected DanceSceneParameter parameter;

		protected DanceSetting setting;

		protected DanceAnimSetting animSetting;

		protected List<ActorController> actors;

		protected ReactiveProperty<ActorController> currentActor;

		protected MapScene mapScene;

		protected PasvSkillManager skillManager;

		protected DanceDressCharaChanger dressChanger;

		private const float HEAD_POSITION_ADD_RATIO = 0.05f;

		private float headPositionRatio;

		private ActorController headPositionAvatar;

		private ActorController headPositionAvatarTmp;

		private Vector3 headPositionTmp;

		public CancellationToken CancellationToken
		{
			get
			{
				return default(CancellationToken);
			}
		}

		public DanceSceneParameter Parameter
		{
			get
			{
				return null;
			}
		}

		public DanceSetting Setting
		{
			get
			{
				return null;
			}
		}

		public DanceAnimSetting AnimSetting
		{
			get
			{
				return null;
			}
		}

		public List<ActorController> Actors
		{
			get
			{
				return null;
			}
		}

		public ReactiveProperty<ActorController> CurrentActor
		{
			get
			{
				return null;
			}
		}

		public MapScene MapScene
		{
			get
			{
				return null;
			}
		}

		public PasvSkillManager SkillManager
		{
			get
			{
				return null;
			}
		}

		public DanceDressCharaChanger DressChanger
		{
			get
			{
				return null;
			}
		}

		public void Setup(CancellationToken cancellationToken, DanceSceneParameter parameter, DanceSetting setting, DanceAnimSetting animSetting, List<ActorController> actors, ReactiveProperty<ActorController> currentActor, MapScene mapScene, PasvSkillManager skillManager, DanceDressCharaChanger dressChanger)
		{
		}

		public virtual UniTask Initialize()
		{
			return default(UniTask);
		}

		public virtual UniTask Play()
		{
			return default(UniTask);
		}

		public virtual void UpdateCamera(ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
		{
		}

		public virtual void Dispose()
		{
		}

		public void CalcAdjustHeadPostion(DanceHeadPositionList headPositionList, int frame, ref Vector3 position, bool isRoot)
		{
		}

		public bool CheckSlotActor(int slotIndex)
		{
			return false;
		}

		public ActorController GetSlotActor(int slotIndex)
		{
			return null;
		}
	}
}
