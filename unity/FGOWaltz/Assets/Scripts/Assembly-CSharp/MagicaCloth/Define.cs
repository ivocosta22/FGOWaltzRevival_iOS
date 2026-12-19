namespace MagicaCloth
{
	public static class Define
	{
		public static class Compute
		{
			public const float CollisionDetectionFriction = 0.5f;

			public const float FrictionDampingRate = 0.6f;

			public const float FrictionMoveRatio = 0.5f;

			public const float ClampPositionMaxVelocity = 1f;

			public const float ClampRotationMaxVelocity = 1f;
		}

		public enum Error
		{
			None = 0,
			InvalidDataHash = 100,
			DataVersionMismatch = 101,
			MeshDataNull = 200,
			MeshDataHashMismatch = 201,
			MeshDataVersionMismatch = 202,
			ClothDataNull = 300,
			ClothDataHashMismatch = 301,
			ClothDataVersionMismatch = 302,
			ClothSelectionHashMismatch = 400,
			ClothSelectionVersionMismatch = 401,
			ClothTargetRootCountMismatch = 500,
			UseTransformNull = 600,
			UseTransformCountZero = 601,
			UseTransformCountMismatch = 602,
			DeformerNull = 700,
			DeformerHashMismatch = 701,
			DeformerVersionMismatch = 702,
			DeformerCountZero = 703,
			DeformerCountMismatch = 704,
			VertexCountZero = 800,
			VertexUseCountZero = 801,
			VertexCountMismatch = 802,
			RootListCountMismatch = 900,
			SelectionDataCountMismatch = 1000,
			SelectionCountZero = 1001,
			CenterTransformNull = 1100,
			SpringDataNull = 1200,
			SpringDataHashMismatch = 1201,
			SpringDataVersionMismatch = 1202,
			TargetObjectNull = 1300,
			SharedMeshNull = 1400,
			SharedMeshCannotRead = 1401,
			MeshOptimizeMismatch = 1500,
			BoneListZero = 1600,
			BoneListNull = 1601,
			OverlappingTransform = 20000,
			AddOverlappingTransform = 20001,
			OldDataVersion = 20002
		}

		public static class OptimizeMesh
		{
			public const int Unknown = 0;

			public const int Nothing = 1;

			public const int Unity2018_On = 16;

			public const int Unity2019_PolygonOrder = 256;

			public const int Unity2019_VertexOrder = 512;
		}

		public static bool IsNormal(Error err)
		{
			return false;
		}

		public static bool IsError(Error err)
		{
			return false;
		}

		public static bool IsWarning(Error err)
		{
			return false;
		}

		public static string GetErrorMessage(Error err)
		{
			return null;
		}
	}
}
