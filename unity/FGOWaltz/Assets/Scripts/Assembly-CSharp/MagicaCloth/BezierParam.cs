using System;
using UnityEngine;

// Rebuild: serialized fields made public so Rebuild.Physics can read the cloth setup.
namespace MagicaCloth
{
	[Serializable]
	public class BezierParam
	{
		[SerializeField]
		public float startValue;

		[SerializeField]
		public float endValue;

		[SerializeField]
		public bool useEndValue;

		[SerializeField]
		public float curveValue;

		[SerializeField]
		public bool useCurveValue;

		public float StartValue
		{
			get
			{
				return 0f;
			}
		}

		public float EndValue
		{
			get
			{
				return 0f;
			}
		}

		public float CurveValue
		{
			get
			{
				return 0f;
			}
		}

		public bool UseCurve
		{
			get
			{
				return false;
			}
		}

		public BezierParam(float val)
		{
		}

		public BezierParam(float sval, float eval)
		{
		}

		public BezierParam(float sval, float eval, bool useEval, float cval, bool useCval)
		{
		}

		public void SetParam(float sval, float eval, bool useEval = true, float cval = 0f, bool useCval = false)
		{
		}

		public float Evaluate(float x)
		{
			return 0f;
		}
	}
}
