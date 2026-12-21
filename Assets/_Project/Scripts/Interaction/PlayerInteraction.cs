using UnityEngine;
using WildForge.Input;
using WildForge.Items;
using WildForge.Survival;

namespace WildForge.Interaction
{
    public sealed class PlayerInteraction : MonoBehaviour
    {
        public Camera viewCamera;
        public PlayerInventory inventory;
        public SurvivalVitals vitals;
        [Min(1f)] public float reach = 3.2f;

        private void Awake()
        {
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (vitals == null) vitals = GetComponent<SurvivalVitals>();
        }

        private void Update()
        {
            if (!(UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileTouchControls.InteractPressed) || viewCamera == null) return;
            if (!Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit, reach)) return;
            var consumable = hit.collider.GetComponentInParent<ConsumableNode>();
            if (consumable != null && consumable.TryConsume(vitals)) return;
            var node = hit.collider.GetComponentInParent<HarvestableNode>();
            if (node != null) node.TryHarvest(inventory);
        }
    }
}