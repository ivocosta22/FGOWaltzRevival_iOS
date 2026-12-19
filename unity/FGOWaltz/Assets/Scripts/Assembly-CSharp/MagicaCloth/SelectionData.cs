using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	[Serializable]
	public class SelectionData : ShareDataObject
	{
		[Serializable]
		public class DeformerSelection : IDataHash
		{
			public List<int> selectData;

			public List<ulong> vertexHashList;

			public int GetDataHash()
			{
				return 0;
			}

			public bool Compare(DeformerSelection data)
			{
				return false;
			}
		}

		private const int DATA_VERSION = 2;

		public const int Invalid = 0;

		public const int Move = 1;

		public const int Fixed = 2;

		public const int Extend = 3;

		public List<DeformerSelection> selectionList;

		public int DeformerCount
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

		public bool Compare(SelectionData sel)
		{
			return false;
		}

		public List<int> GetSelectionData(MeshData meshData, List<MeshData> childMeshDataList)
		{
			return null;
		}

		private int GetSelection(MeshData meshData, int vindex, Dictionary<int, List<uint>> dict, List<MeshData> childMeshDataList, List<Dictionary<ulong, int>> hashList)
		{
			return 0;
		}

		public void SetSelectionData(MeshData meshData, List<int> selects, List<MeshData> childMeshDataList)
		{
		}

		private List<Dictionary<ulong, int>> GetSelectionVertexHashList()
		{
			return null;
		}
	}
}
