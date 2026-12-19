using UnityEngine;

namespace MagicaCloth
{
	public static class GizmoUtility
	{
		public static readonly Color ColorDynamic;

		public static readonly Color ColorKinematic;

		public static readonly Color ColorInvalid;

		public static readonly Color ColorCollider;

		public static readonly Color ColorNonSelectedCollider;

		public static readonly Color ColorTriangle;

		public static readonly Color ColorStructLine;

		public static readonly Color ColorBendLine;

		public static readonly Color ColorNearLine;

		public static readonly Color ColorRotationLine;

		public static readonly Color ColorAdjustLine;

		public static readonly Color ColorAirLine;

		public static readonly Color ColorBasePosition;

		public static readonly Color ColorDirectionMoveLimit;

		public static readonly Color ColorDeformerPoint;

		public static readonly Color ColorDeformerPointRange;

		public static readonly Color ColorWind;

		public static void DrawWireCapsule(Vector3 pos, Quaternion rot, Vector3 scl, Vector3 ldir, Vector3 lup, float length, float startRadius, float endRadius, bool resetMatrix = true)
		{
		}

		public static void DrawWireSphere(Vector3 pos, Quaternion rot, Vector3 scl, float radius, bool drawSphere, bool drawAxis, bool resetMatrix = true)
		{
		}

		public static void DrawWireCube(Vector3 pos, Quaternion rot, Vector3 size, bool resetMatrix = true)
		{
		}

		public static void DrawWireCone(Vector3 pos, Quaternion rot, float length, float radius, int div = 8)
		{
		}

		public static void DrawWireArrow(Vector3 pos, Quaternion rot, Vector3 size, bool cross = false)
		{
		}

		public static void DrawAxis(Vector3 pos, Quaternion rot, float size, bool resetMatrix = true)
		{
		}
	}
}
