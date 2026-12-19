using Unity.Mathematics;

namespace MagicaCloth
{
	public static class MathUtility
	{
		public static float3 Project(float3 v, float3 n)
		{
			return default(float3);
		}

		public static float Angle(float3 v1, float3 v2)
		{
			return 0f;
		}

		public static float3 ClampVector(float3 v, float minlength, float maxlength)
		{
			return default(float3);
		}

		public static float3 ClampAngle(float3 dir, float3 basedir, float maxAngle)
		{
			return default(float3);
		}

		public static quaternion FromToRotation(float3 from, float3 to, float t = 1f)
		{
			return default(quaternion);
		}

		public static quaternion FromToRotation(quaternion from, quaternion to, float t = 1f)
		{
			return default(quaternion);
		}

		public static float Angle(quaternion q)
		{
			return 0f;
		}

		public static float ClosestPtPointSegmentRatio(float3 c, float3 a, float3 b)
		{
			return 0f;
		}

		public static float3 ClosestPtPointSegment(float3 c, float3 a, float3 b)
		{
			return default(float3);
		}

		public static bool IntersectPointPlane(float3 planePos, float3 planeDir, float3 pos, out float3 outpos)
		{
			outpos = default(float3);
			return false;
		}

		public static bool IntersectPointSphere(float3 p, float3 sc, float sr)
		{
			return false;
		}

		public static bool IntersectRaySphere(float3 p, float3 d, float3 sc, float sr, out float3 q, out float t)
		{
			q = default(float3);
			t = default(float);
			return false;
		}

		public static bool IntersectLineSphare(float3 a, float3 b, float3 sc, float sr, out float3 q)
		{
			q = default(float3);
			return false;
		}

		public static bool IntersectRayCone(float3 o, float3 d, float3 c, float3 v, float cost, out float t, out float3 p)
		{
			t = default(float);
			p = default(float3);
			return false;
		}

		public static bool IntersectLineConeSurface(float3 a, float3 b, float3 d, float dlen, float3 c, float3 v, float cost, float3 c1, float3 c2, out float3 p)
		{
			p = default(float3);
			return false;
		}

		public static bool IntersectLineCylinderSurface(float3 sa, float3 sb, float3 p, float3 q, float r, out float t)
		{
			t = default(float);
			return false;
		}

		public static bool IntersectLineCylinderSurface(float3 a, float3 b, float3 c1, float3 c2, float r1, float r2, out float3 p)
		{
			p = default(float3);
			return false;
		}

		public static bool IntersectLineCapsule(float3 a, float3 b, float3 c1, float3 c2, float r1, float r2, out float3 p)
		{
			p = default(float3);
			return false;
		}

		public static bool IntersectTrianglePointDistance(float3 p, float3 p0, float3 p1, float3 p2, float restDist, float compressionStiffness, float stretchStiffness, out float3 corr, out float3 corr0, out float3 corr1, out float3 corr2)
		{
			corr = default(float3);
			corr0 = default(float3);
			corr1 = default(float3);
			corr2 = default(float3);
			return false;
		}

		public static bool IntersectTrianglePointDistanceSide(float3 p, float3 p0, float3 p1, float3 p2, float restDist, float compressionStiffness, float stretchStiffness, float side, out float3 corr, out float3 corr0, out float3 corr1, out float3 corr2)
		{
			corr = default(float3);
			corr0 = default(float3);
			corr1 = default(float3);
			corr2 = default(float3);
			return false;
		}

		public static bool IntersectTrianglePointDistanceSide2(float3 p, float3 p0, float3 p1, float3 p2, float radius, float restDist, float compressionStiffness, float stretchStiffness, float side, out float3 corr, out float3 corr0, out float3 corr1, out float3 corr2)
		{
			corr = default(float3);
			corr0 = default(float3);
			corr1 = default(float3);
			corr2 = default(float3);
			return false;
		}

		public static float DistanceTrianglePoint(float3 p, float3 p0, float3 p1, float3 p2)
		{
			return 0f;
		}

		public static float DistanceTriangleCenter(float3 p, float3 p0, float3 p1, float3 p2)
		{
			return 0f;
		}

		public static float DirectionPointTriangle(float3 p, float3 a, float3 b, float3 c)
		{
			return 0f;
		}

		public static bool IntersectLineTriangle(float3 p, float3 q, float3 a, float3 b, float3 c, out float3 hitpos, out float t, out float3 n)
		{
			hitpos = default(float3);
			t = default(float);
			n = default(float3);
			return false;
		}

		public static float ClosestPtSegmentSegment(float3 p1, float3 q1, float3 p2, float3 q2, out float s, out float t, out float3 c1, out float3 c2)
		{
			s = default(float);
			t = default(float);
			c1 = default(float3);
			c2 = default(float3);
			return 0f;
		}

		public static float GetBezierValue(BezierParam bparam, float t)
		{
			return 0f;
		}

		public static float GetBezierValue(float sval, float eval, float curve, float t)
		{
			return 0f;
		}
	}
}
