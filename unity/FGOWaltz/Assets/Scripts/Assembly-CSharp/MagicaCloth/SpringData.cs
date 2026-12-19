using System;

namespace MagicaCloth
{
	[Serializable]
	public class SpringData : ShareDataObject
	{
		[Serializable]
		public class DeformerData : IDataHash
		{
			public int deformerDataHash;

			public int vertexCount;

			public int[] useVertexIndexList;

			public float[] weightList;

			public int UseVertexCount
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

		public DeformerData deformerData;

		public int UseVertexCount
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
	}
}
