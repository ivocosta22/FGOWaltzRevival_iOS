using System;

namespace CriMana.Detail
{
	public class RendererResourceFactoryPriorityAttribute : Attribute
	{
		public readonly int priority;

		public RendererResourceFactoryPriorityAttribute(int priority)
		{
		}
	}
}
