using Unity.Collections;

namespace MagicaCloth
{
	public static class NativeArrayExtension
	{
		public static void CopyToFast<T, T2>(this NativeArray<T> nativeArray, T2[] array) where T : unmanaged where T2 : struct
		{
		}

		public static void CopyToFast<T, T2>(this NativeArray<T> nativeArray, int startIndex, T2[] array) where T : unmanaged where T2 : struct
		{
		}

		public static void CopyToFast<T>(this NativeArray<T> nativeArray, int startIndex, NativeArray<T> array) where T : unmanaged
		{
		}

		public static void CopyBlock<T>(this NativeArray<T> nativeArray, int sourceIndex, int destinationIndex, int count) where T : unmanaged
		{
		}

		public static void CopyFromFast<T, T2>(this NativeArray<T> nativeArray, T2[] array) where T : unmanaged where T2 : struct
		{
		}

		public static void CopyFromFast<T>(this NativeArray<T> nativeArray, NativeArray<T> array) where T : unmanaged
		{
		}

		public static void CopyFromFast<T, T2>(this NativeArray<T> nativeArray, int startIndex, T2[] array) where T : unmanaged where T2 : struct
		{
		}

		public static void SetValue<T>(this NativeArray<T> nativeArray, int startIndex, int count, T value) where T : unmanaged
		{
		}
	}
}
