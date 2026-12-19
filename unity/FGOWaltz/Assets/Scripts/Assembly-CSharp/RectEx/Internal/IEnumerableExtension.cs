using System;
using System.Collections.Generic;

namespace RectEx.Internal
{
	public static class IEnumerableExtension
	{
		public static IEnumerable<TResult> Merge<TFirst, TSecond, TResult>(this IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> selector)
		{
			return null;
		}
	}
}
