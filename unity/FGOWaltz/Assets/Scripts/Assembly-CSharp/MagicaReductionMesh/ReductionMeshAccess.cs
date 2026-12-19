namespace MagicaReductionMesh
{
	public abstract class ReductionMeshAccess
	{
		protected ReductionMesh parent;

		protected MeshData MeshData
		{
			get
			{
				return null;
			}
		}

		protected ReductionData ReductionData
		{
			get
			{
				return null;
			}
		}

		protected DebugData DebugData
		{
			get
			{
				return null;
			}
		}

		public virtual void SetParent(ReductionMesh parent)
		{
		}
	}
}
