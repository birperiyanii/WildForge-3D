using UnityEngine;

namespace WildForge.Crafting
{
    public sealed class LegacyCraftingStation : MonoBehaviour
    {
        public string stationId = "workbench";
        [Min(.5f)] public float interactionRange = 2.5f;
    }
}
