using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using Dress.Core.Sound;
using Dress.UI.Modal;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.U2D;

namespace Dress.Scenes.DanceProgram
{
	[CreateAssetMenu]
	public class DanceProgramSetting : ScriptableObject
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisplayDialog_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public DanceProgramSetting _003C_003E4__this;

			public ModalLayerController<int> modal;

			private UniTask<int>.Awaiter _003C_003Eu__1;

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

		public static SpriteAtlas SetListBanners;

		public static SpriteAtlas QuestBanners;

		[SerializeField]
		private Sprite[] assessmentImages;

		[SerializeField]
		private GameObject questBannerPrefab;

		[SerializeField]
		private string newEffectPositionLabel;

		[SerializeField]
		private GameObject newEffect;

		[SerializeField]
		private string nextEffectPositionLabel;

		[SerializeField]
		private GameObject nextEffect;

		[SerializeField]
		private string clearEffectPositionLabel;

		[SerializeField]
		private GameObject clearEffect;

		[SerializeField]
		private string prevEffectPositionLabel;

		[SerializeField]
		private GameObject prevEffect;

		[SerializeField]
		private string openEffectPositionLabel;

		[SerializeField]
		private GameObject setlistOpenEffect;

		[SerializeField]
		private GameObject questOpenEffect;

		[SerializeField]
		private GameObject screenMask;

		[Space]
		[SerializeField]
		public int questId;

		[SerializeField]
		public bool firstClear;

		[SerializeField]
		public DateTime dateTime;

		[SerializeField]
		public bool openDialog;

		[SerializeField]
		public bool rebuild;

		public GameObject ScreenMask
		{
			get
			{
				return null;
			}
		}

		public static Sprite GetSetListBannerImage(SetListId id)
		{
			return null;
		}

		public static Sprite GetQuestBannerImage(BannerType id)
		{
			return null;
		}

		public Sprite GetAssessmentImage(AssessmentId id)
		{
			return null;
		}

		public GameObject GetQuestBanner(Transform root)
		{
			return null;
		}

		public GameObject GetNewEffect(Transform root)
		{
			return null;
		}

		public GameObject GetNextEffect(Transform root)
		{
			return null;
		}

		public GameObject GetClearEffect(Transform root)
		{
			return null;
		}

		public GameObject GetPrevEffect(Transform root)
		{
			return null;
		}

		private ParticleEffectPlayer GetOpenEffect(GameObject openEffect, Transform root, SeConstants se)
		{
			return null;
		}

		public ParticleEffectPlayer GetSetListOpenEffect(Transform root, SeConstants se = SeConstants.SYSTEM_SETLIST_OPEN1)
		{
			return null;
		}

		public ParticleEffectPlayer GetQuestOpenEffect(Transform root, SeConstants se = SeConstants.SYSTEM_SETLIST_OPEN2)
		{
			return null;
		}

		private static Transform EffectPosition(Transform root, string label)
		{
			return null;
		}

		public UniTask<int> DisplayDialog(ModalLayerController<int> modal)
		{
			return default(UniTask<int>);
		}
	}
}
