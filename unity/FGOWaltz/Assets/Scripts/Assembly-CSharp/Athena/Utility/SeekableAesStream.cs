using System.IO;
using System.Security.Cryptography;

namespace Athena.Utility
{
	public class SeekableAesStream : Stream
	{
		private Stream baseStream;

		private AesManaged aes;

		private ICryptoTransform encryptor;

		public bool autoDisposeBaseStream { get; set; }

		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public SeekableAesStream(Stream baseStream, string password, byte[] salt)
		{
		}

		public static SeekableAesStream CreateFromBytes(byte[] baseBytes, string password, byte[] salt)
		{
			return null;
		}

		private void cipher(byte[] buffer, int offset, int count, long streamPos)
		{
		}

		public override void Flush()
		{
		}

		public override void SetLength(long value)
		{
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
