using Dress.Character;
using UnityEngine;
using taecg.tools.mobileFastShadow;

namespace Dress.Map
{
	public class ShadowReceiver : MonoBehaviour
	{
		[SerializeField]
		private GameObject mobileFastShadowObject;

		private MobileFastShadow mobileFastShadow;

		private MapSetting mapSetting;

		private ActorController actor;

		private Vector3 tmpVector3;

		private Color tmpColor;

		private float offsetY;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void UpdateShadowColor()
		{
		}

		public void SetMapSetting(MapSetting mapSetting)
		{
		}

		public void SetTarget(ActorController actor, float offset_y = 0f)
		{
		}

		public void SetOffset(float offset_y)
		{
		}
	}
}
