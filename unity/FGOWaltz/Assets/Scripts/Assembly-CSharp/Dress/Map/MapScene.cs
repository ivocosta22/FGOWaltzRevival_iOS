using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.SceneManagement;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Dress.Map
{
	public class MapScene : SubSceneController
	{
		private struct LightData
		{
			public Light light;

			public LightShadows originalShadows;
		}

		[StructLayout((LayoutKind)0, Size = 16)]
		private struct TimeShaderData
		{
			public string name;

			public float ratio;

			public TimeShaderData(string name, float ratio)
			{
				this.name = null;
				this.ratio = 0f;
			}
		}

		private struct TimeMaterialData
		{
			public Material material;

			public float ratio;

			public TimeMaterialData(Material material, float ratio)
			{
				this.material = null;
				this.ratio = 0f;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CUnloadImpl_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MapScene _003C_003E4__this;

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

		private GameObject shadowReceiver;

		private GameObject handle;

		private readonly List<LightData> lights;

		private bool prevShadowSetting;

		private bool start;

		private bool pause;

		private float time;

		private readonly TimeShaderData[] TIME_SHADERS;

		private List<TimeMaterialData> timeMaterials;

		public MapSetting Setting { get; private set; }

		public GameObject LightObject { get; set; }

		private void Update()
		{
		}

		public void Initialize(Scene scene, MapSetting setting, GameObject lightObject, GameObject shadowReceiver)
		{
		}

		public GameObject GetHandle(string handleName)
		{
			return null;
		}

		public void UpdateLightSetting()
		{
		}

		private void UpdateShadowSetting(bool force = false)
		{
		}

		public void UpdatePostProcessSetting()
		{
		}

		public override UniTask UnloadImpl()
		{
			return default(UniTask);
		}

		public void StartGimmick()
		{
		}

		public void SetPause(bool pause)
		{
		}

		public Scene GetScene()
		{
			return default(Scene);
		}
	}
}
