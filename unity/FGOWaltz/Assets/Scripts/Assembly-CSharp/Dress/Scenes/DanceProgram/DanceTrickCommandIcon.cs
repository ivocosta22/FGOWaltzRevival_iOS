using Dress.Scenes.Dance.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Dress.Scenes.DanceProgram
{
	public class DanceTrickCommandIcon : MonoBehaviour
	{
		[SerializeField]
		private Sprite[] arrows;

		[SerializeField]
		private Image image;

		private static int[] angleZ;

		private Note.Recommend command;

		public Note.Recommend Command
		{
			get
			{
				return Note.Recommend.NONE;
			}
			set
			{
			}
		}
	}
}
