using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DebugMenu.Common
{
	public class DebugFpsPanelController : MonoBehaviour
	{
		[SerializeField]
		private Text text;

		private float startTime;

		private int count;

		private float total;

		private float min;

		private float max;

		private readonly StringBuilder sb;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
