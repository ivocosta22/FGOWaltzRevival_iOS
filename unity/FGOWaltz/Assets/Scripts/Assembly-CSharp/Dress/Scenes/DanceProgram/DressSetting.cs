using System;
using Dress.Character;
using UniRx;
using UnityEngine;
using UnityEngine.U2D;

namespace Dress.Scenes.DanceProgram
{
	[CreateAssetMenu]
	public class DressSetting : ScriptableObject
	{
		[Serializable]
		public class Dress
		{
			public int no;

			public string id;

			public Sprite image;

			public CharacterSetting data;

			public bool IsNull
			{
				get
				{
					return false;
				}
			}

			private Dress(int no, string id)
			{
			}

			public static Dress Create(int no, string id)
			{
				return null;
			}

			public void LoadData()
			{
			}
		}

		public static SpriteAtlas DressIcons;

		public static SpriteAtlas IngameDressIcons;

		public static SpriteAtlas TransparentDressIcons;

		[SerializeField]
		private Dress[] slots;

		public ReactiveProperty<string> mainDress;

		public Dress[] Slots
		{
			get
			{
				return null;
			}
		}

		public Dress SetDress(int no, string id)
		{
			return null;
		}

		public void SwapDress(int no1, int no2)
		{
		}
	}
}
