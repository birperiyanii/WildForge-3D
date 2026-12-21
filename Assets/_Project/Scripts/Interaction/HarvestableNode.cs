using UnityEngine;
using WildForge.Items;
using WildForge.World;

namespace WildForge.Interaction
{
    public sealed class HarvestableNode : MonoBehaviour
    {
        public string itemId = "wood";
        [Min(1)] public int yield = 3;
        [Min(1)] public int hitsRequired = 3;
        public string displayName = "Resource";
        private int _hits;
        [HideInInspector] public string persistentId;
        [HideInInspector] public WorldStreamer worldStreamer;
        [HideInInspector] public string sourceKind;
        [HideInInspector] public float regrowSeconds = -1f;

        public bool TryHarvest(PlayerInventory inventory)
        {
            if (inventory == null || _hits >= hitsRequired) return false;
            _hits++;
            if (_hits < hitsRequired) return true;
            var accepted = inventory.Add(itemId, yield);
            if (accepted >= yield)
            {
                if (worldStreamer != null) worldStreamer.MarkResourceDepleted(persistentId, sourceKind, regrowSeconds, transform.position);
                Destroy(gameObject);
            }
            else
            {
                yield -= accepted;
                _hits = 0;
            }
            return accepted > 0;
        }
    }

}
