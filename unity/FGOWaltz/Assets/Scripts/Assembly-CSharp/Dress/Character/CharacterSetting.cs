using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dress.Core.Data;
using UniRx.Async;
using UniRx.Async.CompilerServices;
using UnityEngine;

namespace Dress.Character
{
	[CreateAssetMenu]
	public class CharacterSetting : ScriptableObject
	{
		[Serializable]
		public class CharaEmissionTargetSetting
		{
			public string TargetName;

			public string[] TargetMaterialNames;

			public bool CheckMaterialNameInclude(string name)
			{
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__48 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<CharacterSetting> _003C_003Et__builder;

			public string actorId;

			private UniTask<CharacterSetting>.Awaiter _003C_003Eu__1;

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

		[SerializeField]
		private string charaNo;

		[SerializeField]
		private string clothNo;

		[SerializeField]
		private HeightType hightType;

		[SerializeField]
		public bool canSit;

		[SerializeField]
		public bool canChair;

		[SerializeField]
		private int tensionUpSkillId;

		[SerializeField]
		private string charaName;

		[SerializeField]
		private string costumeName;

		[SerializeField]
		private string costumeName2;

		[SerializeField]
		[TextArea]
		private string flavorText;

		[SerializeField]
		private float heelOffset;

		[SerializeField]
		private float shoeOffset;

		[SerializeField]
		private CharaEmissionTargetSetting[] emissionTargets;

		[SerializeField]
		public string hairFront;

		[SerializeField]
		public bool footTwistAdjst;

		[SerializeField]
		public Vector3 footTwistMinLimit;

		[SerializeField]
		public Vector3 footTwistMaxLimit;

		public static readonly MasterDataCache<string, CharacterSetting> Cache;

		public string CharaNo
		{
			get
			{
				return null;
			}
		}

		public string ClothNo
		{
			get
			{
				return null;
			}
		}

		public string ActorId
		{
			get
			{
				return null;
			}
		}

		public bool IsAdditionalDress
		{
			get
			{
				return false;
			}
		}

		public HeightType HightType
		{
			get
			{
				return HeightType.Base;
			}
		}

		public int TensionUpSkillId
		{
			get
			{
				return 0;
			}
		}

		public string CharaName
		{
			get
			{
				return null;
			}
		}

		public string CostumeName
		{
			get
			{
				return null;
			}
		}

		public string FlavorText
		{
			get
			{
				return null;
			}
		}

		public float HeelOffset
		{
			get
			{
				return 0f;
			}
		}

		public float ShoeOffset
		{
			get
			{
				return 0f;
			}
		}

		public string GetHairFront
		{
			get
			{
				return null;
			}
		}

		public bool LoadResource { get; private set; }

		public CharaEmissionTargetSetting GetCharaEmissionTarget(string targetName)
		{
			return null;
		}

		public static CharacterSetting[] GetAllDress(int servantId, string[] excludeClothNo = null)
		{
			return null;
		}

		public static UniTask<CharacterSetting> Load(string actorId)
		{
			return default(UniTask<CharacterSetting>);
		}
	}
}
