using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Scenes.Home;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dress.Map
{
	public static class MapLoader
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInstantiate_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<MapScene> _003C_003Et__builder;

			public string mapId;

			public MeetConditionStyle meetConditionStyle;

			public GameObject shadowReceiver;

			private string _003Cprefix_003E5__2;

			private Scene _003Cscene_003E5__3;

			private UniTask<Scene>.Awaiter _003C_003Eu__1;

			private UniTask<MapSetting>.Awaiter _003C_003Eu__2;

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

		public static UniTask<MapScene> Instantiate(string mapId, GameObject shadowReceiver, MeetConditionStyle meetConditionStyle = MeetConditionStyle.None)
		{
			return default(UniTask<MapScene>);
		}

		public static void UpdateSetting(MapSetting setting, GameObject shadowReceiver, out GameObject lightObject)
		{
			lightObject = null;
		}
	}
}
