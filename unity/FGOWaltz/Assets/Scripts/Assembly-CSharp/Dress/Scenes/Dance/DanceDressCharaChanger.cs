using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.Core.Common;
using UniRx;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	public class DanceDressCharaChanger
	{
		private class CharaEmissionSet
		{
			public ActorController Actor;

			public List<Material> Materials;

			public Transform ChestTrans;

			public CharaEmissionSet(ActorController actor)
			{
			}

			private void PickUpMaterials()
			{
			}

			private void AddMaterial(Renderer render)
			{
			}

			public void MaterialsDestroy()
			{
			}

			private void GetChestTrans()
			{
			}
		}

		private class ActiveStack
		{
			public int CharaIndex;

			public int StartFrame;

			public int Frame;

			public bool IsActive;

			public ActiveStack(int index, int startFrame, int frame)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceDressCharaChanger _003C_003E4__this;

			public FrameProvider frameProvider;

			public ReactiveProperty<ActorController> currentActor;

			public List<ActorController> actors;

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
		private struct _003CInitalizeLoadResource_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceDressCharaChanger _003C_003E4__this;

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
		private struct _003CChangeActor_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public bool isStart;

			public DanceDressCharaChanger _003C_003E4__this;

			public int index;

			public Action changeEndCallback;

			public int activeFrame;

			private List<Material> _003Cmaterials_003E5__2;

			private List<Material> _003CnewMaterials_003E5__3;

			private Color _003Ccolor_003E5__4;

			private float _003Ccl_003E5__5;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<int>.Awaiter _003C_003Eu__2;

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

		private const string emissionParam = "_EmissionColor";

		private const string targetShaderName = "Toon/SH_NanoToon_F";

		private const string namePref = "(instance)";

		protected FrameProvider frameProvider;

		private List<ActorController> actors;

		private ReactiveProperty<ActorController> currentActor;

		private int lastIndex;

		private List<CharaEmissionSet> charaEmissions;

		private List<ActiveStack> activeStack;

		private GameObject startEffectPref;

		private GameObject endEffectPref;

		private ParticleSystem startEffectParticle;

		private ParticleSystem endEffectParticle;

		private Transform chestTrans;

		private bool pasvPause;

		private int pasvPauseFrame;

		private int pauseTmpFrame;

		private bool isChanging;

		private bool isWaiting;

		private Action endCallback;

		public FrameProvider FrameProvider
		{
			get
			{
				return null;
			}
		}

		public bool IsCharaChanging { get; private set; }

		public void SetEffectPrefab(GameObject startPrefab, GameObject endPrefab)
		{
		}

		public UniTask Initialize(FrameProvider frameProvider, ReactiveProperty<ActorController> currentActor, List<ActorController> actors)
		{
			return default(UniTask);
		}

		private void CheckUpdate(int frame)
		{
		}

		private UniTask InitalizeLoadResource()
		{
			return default(UniTask);
		}

		public UniTask ChangeActor(int index, int activeFrame, bool isStart = true, Action changeEndCallback = null)
		{
			return default(UniTask);
		}

		private void OnDestroy()
		{
		}

		private void ChangeColorSet(List<Material> materials, Color color)
		{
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

		public ActorController GetActorSlotIndex(int slotIndex)
		{
			return null;
		}

		private CharaEmissionSet GetCharaEmissionSetSlotIndex(int slotIndex)
		{
			return null;
		}
	}
}
