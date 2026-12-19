using System;
using System.Collections.Generic;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public class BoneClothTarget : IDataHash, IBoneReplace
	{
		[SerializeField]
		public List<Transform> rootList;

		public int[] parentIndexList;

		public int RootCount
		{
			get
			{
				return 0;
			}
		}

		public int GetDataHash()
		{
			return 0;
		}

		public Transform GetRoot(int index)
		{
			return null;
		}

		public int GetRootIndex(Transform root)
		{
			return 0;
		}

		public void ReplaceBone(Dictionary<Transform, Transform> boneReplaceDict)
		{
		}

		public void AddParentTransform()
		{
		}

		public void RemoveParentTransform()
		{
		}

		public void ResetFuturePredictionParentTransform()
		{
		}
	}
}
