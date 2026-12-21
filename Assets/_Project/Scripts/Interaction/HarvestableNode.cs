using System;
using System.Collections.Generic;
using UnityEngine;
using WildForge.Items;
using WildForge.World;

namespace WildForge.Interaction
{
    [Serializable]
    public sealed class HarvestDrop
    {
        public string itemId;
        public int quantity;
        public HarvestDrop() { }
        public HarvestDrop(string id, int count) { itemId=id; quantity=count; }
    }

    public sealed class HarvestableNode : MonoBehaviour
    {
        public string itemId = "wood";
        [Min(1)] public int yield = 3;
        [Min(1)] public int hitsRequired = 3;
        public string displayName = "Resource";
        public List<HarvestDrop> drops = new List<HarvestDrop>();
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

            var acceptedAny = false;
            if (drops != null && drops.Count > 0)
            {
                foreach (var drop in drops)
                {
                    if (drop == null || drop.quantity <= 0 || string.IsNullOrWhiteSpace(drop.itemId)) continue;
                    var accepted = inventory.Add(drop.itemId, drop.quantity);
                    drop.quantity -= accepted;
                    acceptedAny |= accepted > 0;
                    if (drop.quantity > 0)
                    {
                        _hits = 0;
                        return acceptedAny;
                    }
                }
            }
            else if (yield > 0)
            {
                var accepted = inventory.Add(itemId, yield);
                yield -= accepted;
                acceptedAny = accepted > 0;
                if (yield > 0)
                {
                    _hits = 0;
                    return acceptedAny;
                }
            }

            if (worldStreamer != null)
                worldStreamer.MarkResourceDepleted(persistentId, sourceKind, regrowSeconds, transform.position);
            Destroy(gameObject);
            return acceptedAny;
        }
    }

}
