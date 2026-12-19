using System;

namespace Dress.Core.Sound
{
	[Serializable]
	public class CharacterVoiceDelaySetting
	{
		public string CharaId;

		public VoiceDelaySetting[] VoiceDelays;
	}
}
