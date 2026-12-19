using System;

namespace MagicaCloth
{
	public abstract class MagicaAvatarAccess : IDisposable
	{
		protected MagicaAvatar owner;

		protected MagicaAvatarRuntime Runtime
		{
			get
			{
				return null;
			}
		}

		public void SetParent(MagicaAvatar avatar)
		{
		}

		public abstract void Create();

		public abstract void Dispose();

		public abstract void Active();

		public abstract void Inactive();
	}
}
