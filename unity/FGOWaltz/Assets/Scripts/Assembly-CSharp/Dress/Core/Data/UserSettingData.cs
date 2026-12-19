using System;
using Dress.Core.Graphics;

namespace Dress.Core.Data
{
	[Serializable]
	public class UserSettingData
	{
		public int BgmVolume;

		public int SeVolume;

		public int VoiceVolume;

		public int Graphics;

		public float BgmVolumeReal
		{
			get
			{
				return 0f;
			}
		}

		public float SeVolumeReal
		{
			get
			{
				return 0f;
			}
		}

		public float VoiceVolumeReal
		{
			get
			{
				return 0f;
			}
		}

		public GraphicSetting.GraphicQualityType GraphicQualityType
		{
			get
			{
				return GraphicSetting.GraphicQualityType.LOW;
			}
		}

		public static float GetVolume(int v)
		{
			return 0f;
		}

		public void VolumeInit()
		{
		}

		public void GraphicsInit()
		{
		}

		public static UserSettingData CreateFromJSON(string json)
		{
			return null;
		}

		public string ToJSON()
		{
			return null;
		}
	}
}
