using UnityEngine;
using WildForge.Items;

namespace WildForge.Interaction
{
    public sealed class HarvestableNode : MonoBehaviour
    {
        public string itemId = "wood";
        [Min(1)] public int yield = 3;
        [Min(1)] public int hitsRequired = 3;
        public string displayName = "Resource";
        private int _hits;

        public bool TryHarvest(PlayerInventory inventory)
        {
            if (inventory == null || _hits >= hitsRequired) return false;
            _hits++;
            if (_hits < hitsRequired) return true;
            var accepted = inventory.Add(itemId, yield);
            if (accepted >= yield) Destroy(gameObject);
            else
            {
                yield -= accepted;
                _hits = 0;
            }
            return accepted > 0;
        }
    }

}
