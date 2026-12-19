using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Core.Sound
{
	public class SeManager : IDisposable
	{
		public class SeData
		{
			public SeType type;

			public int id;

			public SePriorityGroup priorityGroup;

			public string key;

			public CriAtomExPlayback playback;

			public CriAtomEx.CueInfo cueInfo;

			public SeData(SeType type, int id, SePriorityGroup priorityGroup, string key, CriAtomExPlayback playback, CriAtomEx.CueInfo cueInfo)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass20_0
		{
			public CriAtomExPlayback playback;

			internal bool _003CPlayInternal_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPlayInternal_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Func<bool>> _003C_003Et__builder;

			public SePriorityGroup priorityGroup;

			public SeManager _003C_003E4__this;

			public string key;

			public bool notOverlap;

			public SeType type;

			public string path;

			public CriFsBinder binder;

			public float startTime;

			private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

			public int id;

			private CriAtomCuePath _003CcuePath_003E5__2;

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
		private struct _003CPlayVoiceWithPlayingCheck_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Func<bool>> _003C_003Et__builder;

			public VoiceSettingInstance setting;

			public VoiceConstants id;

			public SeManager _003C_003E4__this;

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

		private CriFsBinder binder;

		private bool isBind;

		private readonly CriAtomExPlayer player;

		private float seVolume;

		private float voiceVolume;

		private Dictionary<string, SeData> data;

		private List<SeData> noneData;

		private List<SeData> noneDelList;

		private SeData backupSeData;

		public static SeManager Instance { get; private set; }

		private SeManager()
		{
		}

		public static void Initialize(GameObject prefab)
		{
		}

		private void bindCpk(SoundResourceType resourceType, string cpk)
		{
		}

		public void BindReleaseCpk()
		{
		}

		public static void Update()
		{
		}

		public void Dispose()
		{
		}

		private UniTask<Func<bool>> PlayInternal(SeType type, int id, SoundResourceType resourceType, SePriorityGroup priorityGroup, bool notOverlap, string path, float startTime, string key, CriFsBinder binder = null)
		{
			return default(UniTask<Func<bool>>);
		}

		private void StopInternal(SeData sedata)
		{
		}

		private SeData GetSeData(string key)
		{
			return null;
		}

		public void PlaySE(SeConstants id)
		{
		}

		public void StopSE(SeConstants id)
		{
		}

		public void PauseNoneSE()
		{
		}

		public void ResumeNoneSE()
		{
		}

		public void StopNoneSE()
		{
		}

		public void SetFadeVolumeUpdate(float volume)
		{
		}

		public void PlayVoice(VoiceSettingInstance setting, VoiceConstants id)
		{
		}

		public UniTask<Func<bool>> PlayVoiceWithPlayingCheck(VoiceSettingInstance setting, VoiceConstants id)
		{
			return default(UniTask<Func<bool>>);
		}

		public void StopVoice(VoiceSettingInstance setting)
		{
		}

		public void PauseVoice(VoiceSettingInstance setting)
		{
		}

		public void ResumeVoice(VoiceSettingInstance setting)
		{
		}

		public void BackupVoice(VoiceSettingInstance setting)
		{
		}

		public void RecovoryBackupVoice()
		{
		}

		public float GetVoiceLength(VoiceSettingInstance setting)
		{
			return 0f;
		}

		public bool IsVoicePlaying(VoiceSettingInstance setting)
		{
			return false;
		}

		public void SetSeVolume(float volume)
		{
		}

		public void SetVoiceVolume(float volume)
		{
		}

		public CriAtomExPlayer.Status GetStatus()
		{
			return CriAtomExPlayer.Status.Stop;
		}
	}
}
