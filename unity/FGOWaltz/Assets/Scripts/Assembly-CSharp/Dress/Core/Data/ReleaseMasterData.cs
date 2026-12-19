using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Character;
using Dress.DressSkill;
using Dress.PasvSkill;
using Dress.Scenes.Dance;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.U2D;

namespace Dress.Core.Data
{
	[CreateAssetMenu]
	public class ReleaseMasterData : ScriptableObject
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoadAll_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public DressEnv.ReleaseType release;

			private DressEnv.ReleaseType[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private UniTask<ReleaseMasterData>.Awaiter _003C_003Eu__1;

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

		public QuestMasterData[] questMasterData;

		public int tutorialQuestId;

		public int prologueQuestId;

		public int epilogueQuestId;

		public int birthdayQuestId;

		public int specialQuestId;

		public int specialEx1QuestId;

		public int specialEx2QuestId;

		public CharacterSetting[] characters;

		public PasvSkillSetting[] pasvSkills;

		public DressSkillSetting[] dressSkills;

		public DanceSetting[] danceSettings;

		public AchievementData[] achievementData;

		public int danceProgramAllClearReward;

		public string[] customizeFactorTitles;

		[Multiline]
		public string[] homeSceneStrings;

		public SpriteAtlas dressIcons;

		public SpriteAtlas ingameDressIcons;

		public SpriteAtlas transparentDressIcons;

		public SpriteAtlas setListBanners;

		public SpriteAtlas questBanners;

		public static UniTask LoadAll(DressEnv.ReleaseType release)
		{
			return default(UniTask);
		}
	}
}
