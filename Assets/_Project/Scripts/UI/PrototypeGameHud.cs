using UnityEngine;
using WildForge.Items;
using WildForge.Interaction;
using WildForge.Survival;
using WildForge.World;

namespace WildForge.UI
{
    /// <summary>Temporary in-game HUD for the first installable Android prototype.</summary>
    public sealed class PrototypeGameHud : MonoBehaviour
    {
        private PlayerInventory _inventory;
        private SurvivalVitals _vitals;
        private WorldClock _clock;
        private PlayerInteraction _interaction;
        private Texture _woodIcon, _stoneIcon;
        private GUIStyle _title;
        private GUIStyle _label;
        private GUIStyle _value;

        private void Awake()
        {
            _inventory = GetComponent<PlayerInventory>();
            _vitals = GetComponent<SurvivalVitals>();
            _clock = FindFirstObjectByType<WorldClock>();
            _interaction = GetComponent<PlayerInteraction>();
        }

        private void Start()
        {
            if (_interaction == null) _interaction = GetComponent<PlayerInteraction>();
            var icons = gameObject.AddComponent<ItemModelIcon>();
            _woodIcon = icons.Get("wood");
            _stoneIcon = icons.Get("stone");
        }

        private void OnGUI()
        {
            EnsureStyles();
            var scale = Mathf.Clamp(Screen.width / 900f, 0.82f, 1.35f);
            var panelWidth = 224f * scale;
            var panelHeight = 154f * scale;
            var left = new Rect(16f, 16f, panelWidth, panelHeight);
            GUI.color = new Color(0.035f, 0.045f, 0.05f, 0.86f);
            GUI.Box(left, GUIContent.none);
            GUI.color = Color.white;

            GUI.Label(new Rect(left.x + 12f, left.y + 8f, panelWidth - 24f, 24f),
                "WILDFORGE  /  SURVIVAL", _title);
            if (_clock != null)
                GUI.Label(new Rect(left.x + 12f, left.y + 34f, panelWidth - 24f, 20f),
                    $"DAY {_clock.dayNumber}     {_clock.TimeLabel}", _label);

            if (_vitals != null)
            {
                DrawBar(left.x + 12f, left.y + 61f, panelWidth - 24f, "HEALTH", _vitals.health);
                DrawBar(left.x + 12f, left.y + 82f, panelWidth - 24f, "HUNGER", _vitals.hunger);
                DrawBar(left.x + 12f, left.y + 103f, panelWidth - 24f, "THIRST", _vitals.thirst);
                DrawBar(left.x + 12f, left.y + 124f, panelWidth - 24f, "ENERGY", _vitals.energy);
            }

            var inventoryWidth = 190f * scale;
            var inventoryRect = new Rect(Screen.width - inventoryWidth - 16f, 16f, inventoryWidth, 82f * scale);
            GUI.color = new Color(0.035f, 0.045f, 0.05f, 0.86f);
            GUI.Box(inventoryRect, GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(inventoryRect.x + 12f, inventoryRect.y + 8f, inventoryWidth - 24f, 22f), "BACKPACK", _title);
            if (_woodIcon != null) GUI.DrawTexture(new Rect(inventoryRect.x + 8f, inventoryRect.y + 32f, 24f, 24f), _woodIcon, ScaleMode.ScaleToFit);
            if (_stoneIcon != null) GUI.DrawTexture(new Rect(inventoryRect.x + 8f, inventoryRect.y + 54f, 24f, 24f), _stoneIcon, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(inventoryRect.x + 36f, inventoryRect.y + 35f, inventoryWidth - 48f, 22f),
                $"WOOD   {(_inventory == null ? 0 : _inventory.Count("wood"))}", _value);
            GUI.Label(new Rect(inventoryRect.x + 36f, inventoryRect.y + 56f, inventoryWidth - 48f, 22f),
                $"STONE  {(_inventory == null ? 0 : _inventory.Count("stone"))}", _value);

            var centerX = Screen.width * 0.5f;
            var centerY = Screen.height * 0.5f;
            GUI.color = new Color(1f, 1f, 1f, 0.78f);
            GUI.Box(new Rect(centerX - 2f, centerY - 2f, 4f, 4f), GUIContent.none);
            GUI.color = Color.white;

            var hint = Application.isMobilePlatform
                ? "Sol joystick: hareket   |   Sag alan: kamerayi cevir   |   USE: kaynak topla"
                : "WASD: move   |   Mouse: look   |   E: harvest   |   V: camera";
            var hintWidth = Mathf.Min(Screen.width - 32f, 620f * scale);
            GUI.Label(new Rect((Screen.width - hintWidth) * 0.5f, Screen.height - 32f, hintWidth, 24f), hint, _label);

            if (_interaction != null && !string.IsNullOrEmpty(_interaction.StatusMessage))
            {
                var messageWidth = Mathf.Min(Screen.width - 40f, 340f * scale);
                var messageRect = new Rect((Screen.width - messageWidth) * 0.5f, Screen.height - 72f, messageWidth, 30f);
                GUI.color = new Color(0.035f, 0.045f, 0.05f, 0.88f);
                GUI.Box(messageRect, GUIContent.none);
                GUI.color = Color.white;
                GUI.Label(new Rect(messageRect.x + 8f, messageRect.y + 5f, messageRect.width - 16f, 20f),
                    _interaction.StatusMessage, _value);
            }
        }

        private void EnsureStyles()
        {
            if (_title != null) return;
            _title = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            _label = new GUIStyle(GUI.skin.label) { fontSize = 11, normal = { textColor = new Color(0.82f, 0.86f, 0.84f) } };
            _value = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        }

        private static void DrawBar(float x, float y, float width, string name, float amount)
        {
            GUI.Label(new Rect(x, y, 58f, 18f), name);
            GUI.color = new Color(1f, 1f, 1f, 0.16f);
            GUI.Box(new Rect(x + 62f, y + 3f, width - 62f, 11f), GUIContent.none);
            GUI.color = amount < 25f ? new Color(0.88f, 0.28f, 0.22f) : new Color(0.36f, 0.72f, 0.45f);
            GUI.Box(new Rect(x + 64f, y + 5f, (width - 66f) * Mathf.Clamp01(amount / 100f), 7f), GUIContent.none);
            GUI.color = Color.white;
        }
    }
}