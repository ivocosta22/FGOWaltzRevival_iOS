using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Sound;
using OneLine;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Scenes.Dance
{
	[CreateAssetMenu]
	public class DanceGlobalSetting : ScriptableObject
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DanceGlobalSetting instance;

			private UniTask<DanceGlobalSetting>.Awaiter _003C_003Eu__1;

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

		[Separator]
		[SerializeField]
		public NoteSettingSet[] noteSet;

		[Separator]
		[SerializeField]
		private float[] zoomAssessment;

		[SerializeField]
		private float zoom90;

		[Separator]
		[SerializeField]
		private Color nomalStrColor;

		[SerializeField]
		private Color tensionUpStrColor;

		[SerializeField]
		private Color perfectUpStrColor;

		[SerializeField]
		private Color dressSkillStrColor;

		[Separator]
		[SerializeField]
		private float dressChangeWhiteInSpeed;

		[SerializeField]
		private float dressChangeWhiteOutSpeed;

		[Separator]
		[SerializeField]
		private CharacterVoiceDelaySetting[] tensionUpSceneVoiceDelaySettings;

		[Separator]
		[SerializeField]
		private int danceStartCrossfadeFrame;

		[SerializeField]
		private int danceAutoIdleFadeoutTime;

		[SerializeField]
		private int danceStartVoiceDelayTime;

		private bool isInstantiate;

		public Color NomalStrColor
		{
			get
			{
				return default(Color);
			}
		}

		public Color TensionUpStrColor
		{
			get
			{
				return default(Color);
			}
		}

		public Color PerfectUpStrColor
		{
			get
			{
				return default(Color);
			}
		}

		public Color DressSkillStrColor
		{
			get
			{
				return default(Color);
			}
		}

		public float DressChangeWhiteInSpeed
		{
			get
			{
				return 0f;
			}
		}

		public float DressChangeWhiteOutSpeed
		{
			get
			{
				return 0f;
			}
		}

		public int DanceStartCrossfadeFrame
		{
			get
			{
				return 0;
			}
		}

		public int DanceAutoIdleFadeoutTime
		{
			get
			{
				return 0;
			}
		}

		public int DanceStartVoiceDelayTime
		{
			get
			{
				return 0;
			}
		}

		public static DanceGlobalSetting Instance { get; private set; }

		public float GetTensionUpVoiceDelayFrame(string charaId, VoiceConstants voice)
		{
			return 0f;
		}

		public float GetAssessmentZoomSize(NoteJudge judge, bool ratioGt90)
		{
			return 0f;
		}

		public NoteSetting GetNoteSetting(Difficulty difficulty, bool isHighttouc)
		{
			foreach (var s in noteSet)
				if ((int)s.difficulty == (int)difficulty || s.difficulty == SettingDifficulty.ALL)
					return isHighttouc ? s.hightouchNote : s.tapNote;
			return null;
		}

		public static UniTask Load(DanceGlobalSetting instance = null)
		{
			return default(UniTask);
		}

		public static void Unload()
		{
		}

		private void SaveToJson()
		{
		}
	}
}
