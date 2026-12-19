using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;

namespace Dress.Scenes.Dance.Model
{
	[Serializable]
	public class Score
	{
		[Serializable]
		private class NoteData
		{
			public int t;

			public List<float> p;

			public int[] vfs;

			public int[] jfs;

			public int rcm;

			public List<float> p2;

			public List<float> p3;

			public int endf;
		}

		[Serializable]
		private class ScoreData
		{
			public int frm;

			public List<NoteData> n;
		}

		[Serializable]
		private class ScoreDataList
		{
			public List<ScoreData> list;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Score> _003C_003Et__builder;

			public int songId;

			public Difficulty difficulty;

			public int bpm;

			public DanceSetting.NoteAdjust adjust;

			private UniTask<UnityEngine.TextAsset>.Awaiter _003C_003Eu__1;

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
		private struct _003CLoadDressSkill_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Score[]> _003C_003Et__builder;

			public string[] dressSkillNotes;

			public int bpm;

			public DanceSetting.NoteAdjust adjust;

			private Score[] _003Cnotes_003E5__2;

			private int _003Ci_003E5__3;

			private UniTask<UnityEngine.TextAsset>.Awaiter _003C_003Eu__1;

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

		private const int RETURN_NOTHING_FRAME = 135;

		public List<Note> notes;

		public Score()
		{
		}

		public Score(string json, int bpm, DanceSetting.NoteAdjust adjust)
		{
		}

		private List<ScoreData> LoadFromJson(string json)
		{
			return null;
		}

		private bool CreateNotes(List<ScoreData> scoreData, int bpm, DanceSetting.NoteAdjust adjust)
		{
			return false;
		}

		public void SortNotes()
		{
		}

		public static UniTask<Score> Load(int songId, Difficulty difficulty, int bpm, DanceSetting.NoteAdjust adjust)
		{
			return default(UniTask<Score>);
		}

		public static UniTask<Score[]> LoadDressSkill(string[] dressSkillNotes, int bpm, DanceSetting.NoteAdjust adjust)
		{
			return default(UniTask<Score[]>);
		}

		public void GetStartNotes(int prevFrame, int nowFrame, List<Note> list)
		{
		}

		public int GetNextReturnFrame(int nowFrame)
		{
			return 0;
		}
	}
}
