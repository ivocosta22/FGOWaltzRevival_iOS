using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotNumber : MonoBehaviour
{
	[SerializeField]
	private Sprite background_1st;

	[SerializeField]
	private Sprite background_others;

	private Image background;

	private TextMeshProUGUI numberText;

	public static readonly string[] numbers;

	private int no;

	public int No
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}
}
