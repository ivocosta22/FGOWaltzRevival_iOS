using System.Runtime.InteropServices;
using Dress.Scenes.Home;
using UnityEngine;

[ExecuteInEditMode]
public class HomeCharaPositionObject : MonoBehaviour
{
	[StructLayout((LayoutKind)0, Size = 32)]
	public struct HomeCharPosition
	{
		public MeetConditionStyle style;

		public Vector3 position;

		public Quaternion rotation;
	}

	[SerializeField]
	private MeetConditionStyle style;

	public HomeCharaPositionSceneController sceneController;

	private void OnEnable()
	{
	}

	public HomeCharPosition GetPositionData()
	{
		return default(HomeCharPosition);
	}
}
