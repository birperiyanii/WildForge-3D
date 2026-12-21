using UnityEngine;
using WildForge.Survival;

namespace WildForge.Interaction
{
    public sealed class ConsumableNode : MonoBehaviour
    {
        [Min(0f)] public float nutrition = 0f;
        [Min(0f)] public float hydration = 0f;
        [Min(0f)] public float energyRestore = 0f;
        [Min(1)] public int usesRemaining = 4;
        public string displayName = "Consumable";

        public bool TryConsume(SurvivalVitals vitals)
        {
            if (vitals == null || usesRemaining <= 0) return false;
            vitals.Consume(nutrition, hydration, energyRestore);
            usesRemaining--;
            if (usesRemaining <= 0) Destroy(gameObject);
            return true;
        }
    }
}