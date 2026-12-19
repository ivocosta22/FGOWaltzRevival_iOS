using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class MagicaAvatarRuntime : MagicaAvatarAccess
	{
		private Dictionary<string, Transform> boneDict;

		private Dictionary<Transform, int> boneReferenceDict;

		private List<MagicaAvatarParts> avatarPartsList;

		public int AvatarPartsCount
		{
			get
			{
				return 0;
			}
		}

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public override void Active()
		{
		}

		public override void Inactive()
		{
		}

		public MagicaAvatarParts GetAvatarParts(int index)
		{
			return null;
		}

		private void CreateBoneDict()
		{
		}

		public List<Transform> CheckOverlappingTransform()
		{
			return null;
		}

		public int AddAvatarParts(MagicaAvatarParts parts)
		{
			return 0;
		}

		private void AddBone(Transform root, Transform croot, Transform bone)
		{
		}

		private void ReplaceSkinMeshRenderer(SkinnedMeshRenderer skinRenderer, Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		private void ReplaceMagicaComponent(CoreComponent comp, Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		public void RemoveAvatarParts(MagicaAvatarParts parts)
		{
		}

		public void RemoveAvatarParts(int partsId)
		{
		}
	}
}
