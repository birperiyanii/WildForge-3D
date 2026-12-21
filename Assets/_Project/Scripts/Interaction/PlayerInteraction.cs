using UnityEngine;
using WildForge.Input;
using WildForge.Items;
using WildForge.Survival;
using WildForge.Farming;

namespace WildForge.Interaction
{
    public sealed class PlayerInteraction : MonoBehaviour
    {
        public Camera viewCamera;
        public PlayerInventory inventory;
        public SurvivalVitals vitals;
        public FarmingSystem farming;
        [Min(1f)] public float reach = 3.2f;
        public string StatusMessage { get; private set; }
        private float _statusTimer;

        private void Awake()
        {
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (vitals == null) vitals = GetComponent<SurvivalVitals>();
            if (farming == null) farming = GetComponent<FarmingSystem>();
        }

        private void Update()
        {
            if (_statusTimer > 0f) _statusTimer -= Time.deltaTime;
            else StatusMessage = string.Empty;

            var pressed = Application.isMobilePlatform
                ? MobileTouchControls.InteractPressed
                : UnityEngine.Input.GetKeyDown(KeyCode.E);
            if (!pressed || viewCamera == null) return;

            if (!Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out var hit, reach))
            {
                ShowMessage("No target in reach");
                return;
            }

            if (farming != null && farming.TryInteract(hit, out var farmMessage))
            {
                ShowMessage(farmMessage);
                return;
            }

            var consumable = hit.collider.GetComponentInParent<ConsumableNode>();
            if (consumable != null)
            {
                var label = consumable.displayName;
                if (consumable.TryConsume(vitals)) ShowMessage("Used: " + label);
                return;
            }

            var node = hit.collider.GetComponentInParent<HarvestableNode>();
            if (node != null)
            {
                var label = node.displayName;
                ShowMessage(node.TryHarvest(inventory) ? "Gathering: " + label : "Inventory full");
                return;
            }

            ShowMessage("Nothing to use here");
        }

        private void ShowMessage(string message)
        {
            StatusMessage = message;
            _statusTimer = 1.6f;
        }
    }
}
