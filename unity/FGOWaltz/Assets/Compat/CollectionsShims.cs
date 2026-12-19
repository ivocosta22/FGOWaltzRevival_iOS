// Compile-only stand-ins for Unity.Collections types removed since 2018 (used by the MagicaCloth
// stubs, which the rebuild replaces with a free spring-bone solver).
namespace Unity.Collections
{
    public struct NativeMultiHashMap<TKey, TValue> where TKey : unmanaged, System.IEquatable<TKey> where TValue : unmanaged
    {
        public bool IsCreated => false;
        public void Dispose() { }
    }

    public struct NativeMultiHashMapIterator<TKey> where TKey : unmanaged { }
}
