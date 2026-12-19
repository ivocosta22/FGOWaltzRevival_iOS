using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.Scenes.Dance.Model;
using Dress.UI.Modal;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class QuestInfoWindow : ModalLayerController<int>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCreate_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ModalLayerController<int>> _003C_003Et__builder;

			public QuestMissionData[] missions;

			public QuestData quest;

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
		private struct _003CClose_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public QuestInfoWindow _003C_003E4__this;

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
		private struct _003COpen_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public QuestInfoWindow _003C_003E4__this;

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

		[CompilerGenerated]
		private readonly bool EnabledCloseOnBackdropTapped__BackingField;

		[SerializeField]
		private MissionPanel[] missionTable;

		[SerializeField]
		private Button button;

		[SerializeField]
		private Animator animator;

		private Func<PointModel> paramaterRefresh;

		private PointModel currentPointModel;

		private int[] startAchievement;

		private int[] currentAchievement;

		private QuestMissionData[] missionsData;

		internal override bool EnabledCloseOnBackdropTapped
		{
			[CompilerGenerated]
			get
			{
				return EnabledCloseOnBackdropTapped__BackingField;
			}
		}

		protected override void Awake()
		{
		}

		public static UniTask<ModalLayerController<int>> Create(QuestMissionData[] missions, QuestData quest)
		{
			return default(UniTask<ModalLayerController<int>>);
		}

		public void Initialize(QuestMissionData[] missions, QuestData quest, int[] start = null, Func<PointModel> paramRefresh = null)
		{
		}

		private void MissionTableInitialize(QuestMissionData[] missions, int[] missionAchievement)
		{
		}

		public void ParamUpdate()
		{
		}

		internal override UniTask Close()
		{
			return default(UniTask);
		}

		internal override UniTask Open()
		{
			return default(UniTask);
		}
	}
}
