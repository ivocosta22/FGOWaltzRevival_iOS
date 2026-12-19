using System.Runtime.InteropServices;

namespace MagicaCloth
{
	[StructLayout((LayoutKind)0, Size = 16)]
	public struct CurveParam
	{
		public float sval;

		public float eval;

		public float cval;

		public int useCurve;

		public CurveParam(float value)
		{
			sval = 0f;
			eval = 0f;
			cval = 0f;
			useCurve = 0;
		}

		public CurveParam(float svalue, float evalue)
		{
			sval = 0f;
			eval = 0f;
			cval = 0f;
			useCurve = 0;
		}

		public CurveParam(BezierParam bezier)
		{
			sval = 0f;
			eval = 0f;
			cval = 0f;
			useCurve = 0;
		}

		public void Setup(BezierParam bezier)
		{
		}

		public float Evaluate(float t)
		{
			return 0f;
		}
	}
}
