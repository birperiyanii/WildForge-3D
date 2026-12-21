using UnityEngine;
using WildForge.Input;
using WildForge.Items;

namespace WildForge.Interaction
{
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
            if (!(UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileTouchControls.InteractPressed) || viewCamera == null) return;
            if (!Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit, reach)) return;
            var node = hit.collider.GetComponentInParent<HarvestableNode>();
            if (node != null) node.TryHarvest(inventory);
        }
    }
}