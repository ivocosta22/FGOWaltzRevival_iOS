using Dress.Scenes.Dance.Model;
using UnityEngine;

namespace Dress.Scenes.Dance.Notes
{
	public class SlideMesh : MonoBehaviour
	{
		private GameObject slideObject;

		private Mesh slideMesh;

		private static readonly int vs;

		private Vector3 tmpNormal;

		private Vector3[] tmpCenterPosList;

		private Vector3[] tmpNormalVecList;

		private Vector3[] tmpVertList;

		private Vector2[] tmpUVList;

		private int[] tmpTriList;

		private Vector2[] tmpUVConst;

		private void Awake()
		{
		}

		public void SetActive(bool active)
		{
		}

		private void Update()
		{
		}

		public void UpdateSlideMesh(float ringScale, Note note, int LivedFrame)
		{
		}
	}
}
