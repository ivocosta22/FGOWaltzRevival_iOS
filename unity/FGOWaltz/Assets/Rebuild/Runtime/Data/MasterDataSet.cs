using Dress.Core.Data;
using UnityEngine;

namespace Rebuild.Data
{
    /// The ReleaseMasterData assets in release order (-1, 0, 1, 2). Lives in Resources/MasterDataSet.
    [CreateAssetMenu(menuName = "Rebuild/Master Data Set")]
    public class MasterDataSet : ScriptableObject
    {
        public ReleaseMasterData[] releases;
    }
}
