using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class MeshData : ShareDataObject
	{
		[Serializable]
		[StructLayout((LayoutKind)0, Size = 44)]
		public struct VertexWeight
		{
			public Vector3 localPos;

			public Vector3 localNor;

			public Vector3 localTan;

			public int parentIndex;

			public float weight;
		}

		[Serializable]
		public class ChildData : IDataHash
		{
			public int childDataHash;

			public int vertexCount;

			public uint[] vertexInfoList;

			public VertexWeight[] vertexWeightList;

			public int[] parentIndexList;

			public int VertexCount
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
		}

		private const int DATA_VERSION = 2;

		public bool isSkinning;

		public int vertexCount;

		public uint[] vertexInfoList;

		public VertexWeight[] vertexWeightList;

		public ulong[] vertexHashList;

		public Vector2[] uvList;

		public int lineCount;

		public int[] lineList;

		public int triangleCount;

		public int[] triangleList;

		public int boneCount;

		public uint[] vertexToTriangleInfoList;

		public int[] vertexToTriangleIndexList;

		public List<ChildData> childDataList;

		public int VertexCount
		{
			get
			{
				return 0;
			}
		}

		public int VertexHashCount
		{
			get
			{
				return 0;
			}
		}

		public int WeightCount
		{
			get
			{
				return 0;
			}
		}

		public int LineCount
		{
			get
			{
				return 0;
			}
		}

		public int TriangleCount
		{
			get
			{
				return 0;
			}
		}

		public int BoneCount
		{
			get
			{
				return 0;
			}
		}

		public int ChildCount
		{
			get
			{
				return 0;
			}
		}

		public override int GetDataHash()
		{
			return 0;
		}

		public override int GetVersion()
		{
			return 0;
		}

		public override Define.Error VerifyData()
		{
			return Define.Error.None;
		}

		public Dictionary<int, List<uint>> GetVirtualToChildVertexDict()
		{
			return null;
		}

		public List<int> ExtendSelection(List<int> originalSelection, bool extendNext, bool extendWeight)
		{
			return null;
		}
	}
}
