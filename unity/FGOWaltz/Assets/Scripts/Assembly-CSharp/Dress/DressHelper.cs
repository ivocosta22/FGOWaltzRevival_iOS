using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Sound;
using Dress.Scenes.Dance;
using Dress.Scenes.Dance.Model;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress
{
	public static class DressHelper
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGetBgmHomeId_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<BgmConstants> _003C_003Et__builder;

			private UniTask<System.DateTime>.Awaiter _003C_003Eu__1;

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

		public const int DEFAULT_FPS = 60;

		public static int TimeToFrame(float time, int fps = 60)
		{
			return 0;
		}

		public static float FrameToTime(int frame, int fps = 60)
		{
			return 0f;
		}

		public static int BeatToFrame(Beat beat, DanceSetting setting)
		{
			return BeatToFrame(beat.Value, setting.bpm);
		}

		public static int BeatToFrame(Beat beat, int bpm)
		{
			return BeatToFrame(beat.Value, bpm);
		}

		// Ported from the ISIL (Rebuild): frames = beat * (1 / (bpm / 60)) * 60, truncated.
		public static int BeatToFrame(float beat, int bpm)
		{
			float secPerBeat = 1f / (bpm / 60f);
			return (int)(float)(secPerBeat * 60f * beat); // (float): round to single precision like the ARM original, not Mono's double
		}

		public static float Range(float v, float min, float max)
		{
			return 0f;
		}

		public static bool Range(ref float v, float min, float max)
		{
			return false;
		}

		public static int Range(int v, int min, int max)
		{
			return 0;
		}

		public static int Sum(int[] list, int start = 0, int length = -1)
		{
			return 0;
		}

		public static float Ratio(float now, float min, float max)
		{
			return 0f;
		}

		public static float RangeRatio(float ratio, float min, float max)
		{
			return 0f;
		}

		public static string ToString(Vector3 v)
		{
			return null;
		}

		public static string ToString(Quaternion q)
		{
			return null;
		}

		public static AnimatorOverrideController ReplaceAnimatorController(RuntimeAnimatorController org, AnimatorOverrideController replace)
		{
			return null;
		}

		public static AnimatorOverrideController ReplaceAnimatorController(RuntimeAnimatorController org, string name, AnimationClip clip)
		{
			return null;
		}

		public static UniTask<BgmConstants> GetBgmHomeId()
		{
			return default(UniTask<BgmConstants>);
		}
	}
}
