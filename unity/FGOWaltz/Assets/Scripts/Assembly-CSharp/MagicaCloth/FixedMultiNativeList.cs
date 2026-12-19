using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class FixedMultiNativeList<T> : IDisposable where T : unmanaged
	{
		private NativeArray<T> nativeArray;

		private int nativeLength;

		private List<ChunkData> emptyChunkList;

		private List<ChunkData> useChunkList;

		private int chunkSeed;

		private int initLength;

		private T emptyElement;

		private int useLength;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public int ChunkCount
		{
			get
			{
				return 0;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		public T get_Item(int index)
		{
			return default(T);
		}

		public void Dispose()
		{
		}

		public void SetEmptyElement(T empty)
		{
		}

		public ChunkData AddChunk(int length)
		{
			return default(ChunkData);
		}

		public void RemoveChunk(int chunkNo)
		{
		}

		public void RemoveChunk(ChunkData chunk)
		{
		}

		public ChunkData AddData(ChunkData chunk, T data)
		{
			return default(ChunkData);
		}

		public ChunkData RemoveData(ChunkData chunk, T data)
		{
			return default(ChunkData);
		}

		public ChunkData ClearData(ChunkData chunk)
		{
			return default(ChunkData);
		}

		public NativeArray<T> ToJobArray()
		{
			return default(NativeArray<T>);
		}

		public override string ToString()
		{
			return null;
		}
	}
}
