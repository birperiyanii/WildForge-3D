using UnityEngine;
using WildForge.Survival;
using WildForge.World;

namespace WildForge.UI
{
    /// <summary>Development-only needs readout; replace with the production HUD before release.</summary>
    public sealed class SurvivalDebugHud : MonoBehaviour
    {
        private SurvivalVitals _vitals;
        private WorldClock _clock;

        private void Awake()
        {
            _vitals = GetComponent<SurvivalVitals>();
            _clock = FindFirstObjectByType<WorldClock>();
        }

        private void OnGUI()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (_vitals == null) return;
            var oldColor = GUI.color;
            var panel = new Rect(18f, 18f, 220f, 154f);
            GUI.color = new Color(0.025f, 0.03f, 0.035f, 0.82f);
            GUI.Box(panel, GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(30f, 26f, 195f, 22f), _clock == null
                ? "WILDFORGE // SURVIVAL"
                : $"DAY {_clock.dayNumber}  //  {_clock.TimeLabel}");
            DrawBar("HEALTH", _vitals.health, 52f);
            DrawBar("HUNGER", _vitals.hunger, 76f);
            DrawBar("THIRST", _vitals.thirst, 100f);
            DrawBar("ENERGY", _vitals.energy, 124f);
            GUI.color = oldColor;
#endif
        }

        private static void DrawBar(string label, float value, float y)
        {
            GUI.Label(new Rect(30f, y, 58f, 18f), label);
            GUI.Box(new Rect(92f, y + 2f, 132f, 14f), GUIContent.none);
            var previous = GUI.color;
            GUI.color = value < 25f ? new Color(0.85f, 0.25f, 0.2f) : new Color(0.35f, 0.72f, 0.42f);
            GUI.Box(new Rect(94f, y + 4f, 128f * Mathf.Clamp01(value / 100f), 10f), GUIContent.none);
            GUI.color = previous;
        }
    }
}