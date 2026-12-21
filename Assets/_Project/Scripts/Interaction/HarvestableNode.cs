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
            if (accepted > 0) Destroy(gameObject);
            else _hits = hitsRequired - 1;
            return accepted > 0;
        }
    }

    public sealed class PlayerInteraction : MonoBehaviour
    {
        public Camera viewCamera;
        public PlayerInventory inventory;
        [Min(1f)] public float reach = 3.2f;

        private void Awake()
        {
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.E) || viewCamera == null) return;
            if (!Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit, reach)) return;
            var node = hit.collider.GetComponentInParent<HarvestableNode>();
            if (node != null) node.TryHarvest(inventory);
        }
    }
}