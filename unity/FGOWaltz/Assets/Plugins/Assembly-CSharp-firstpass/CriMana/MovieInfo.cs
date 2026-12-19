using System.Runtime.InteropServices;

namespace CriMana
{
	[StructLayout((LayoutKind)0)]
	public class MovieInfo
	{
		private uint _reserved1;

		private uint _hasAlpha;

		public uint width;

		public uint height;

		public uint dispWidth;

		public uint dispHeight;

		public uint framerateN;

		public uint framerateD;

		public uint totalFrames;

		private uint _codecType;

		private uint _alphaCodecType;

		public uint numAudioStreams;

		public AudioInfo[] audioPrm;

		public uint numSubtitleChannels;

		public uint maxSubtitleSize;

		public uint maxChunkSize;

		public bool hasAlpha
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public CodecType codecType
		{
			get
			{
				return CodecType.Unknown;
			}
			set
			{
			}
		}

		public CodecType alphaCodecType
		{
			get
			{
				return CodecType.Unknown;
			}
			set
			{
			}
		}
	}
}
