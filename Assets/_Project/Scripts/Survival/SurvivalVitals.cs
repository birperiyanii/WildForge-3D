using System;
using UnityEngine;

namespace WildForge.Survival
{
    [Serializable]
    public sealed class SurvivalSnapshot
    {
        public float health = 100f;
        public float hunger = 100f;
        public float thirst = 100f;
        public float energy = 100f;
        public float bodyTemperatureC = 37f;
        public float wetness;
    }

    /// <summary>Initial needs model. Rates are real-time seconds and will later be driven by world time.</summary>
    public sealed class SurvivalVitals : MonoBehaviour
    {
        [Header("Current state")]
        [Range(0f, 100f)] public float health = 100f;
        [Range(0f, 100f)] public float hunger = 100f;
        [Range(0f, 100f)] public float thirst = 100f;
        [Range(0f, 100f)] public float energy = 100f;
        [Range(30f, 42f)] public float bodyTemperatureC = 37f;
        [Range(0f, 100f)] public float wetness;

        [Header("Rates per real-time second")]
        [Min(0f)] public float hungerDrain = 0.025f;
        [Min(0f)] public float thirstDrain = 0.045f;
        [Min(0f)] public float idleEnergyRecovery = 0.018f;
        [Min(0f)] public float movementEnergyDrain = 0.006f;
        [Min(0f)] public float starvationDamage = 0.45f;
        [Min(0f)] public float dehydrationDamage = 0.8f;
        [Min(0f)] public float naturalRecovery = 0.12f;

        public bool IsDead => health <= 0f;

        private void Update()
        {
            var dt = Time.deltaTime;
            hunger = Mathf.Max(0f, hunger - hungerDrain * dt);
            thirst = Mathf.Max(0f, thirst - thirstDrain * dt);

            var controller = GetComponent<CharacterController>();
            if (controller != null && controller.velocity.magnitude >= 0.15f)
                energy = Mathf.Max(0f, energy - movementEnergyDrain * dt);
            else
                energy = Mathf.Min(100f, energy + idleEnergyRecovery * dt);

            if (hunger <= 0f) ApplyDamage(starvationDamage * dt);
            if (thirst <= 0f) ApplyDamage(dehydrationDamage * dt);

            if (hunger > 60f && thirst > 60f && energy > 25f && health > 0f)
                health = Mathf.Min(100f, health + naturalRecovery * dt);

            if (bodyTemperatureC < 35f || bodyTemperatureC > 39f)
                ApplyDamage(Mathf.Abs(bodyTemperatureC - 37f) * 0.025f * dt);
        }

        public void ApplyDamage(float amount)
        {
            if (amount > 0f) health = Mathf.Max(0f, health - amount);
        }

        public void RestoreHealth(float amount)
        {
            if (amount > 0f && !IsDead) health = Mathf.Min(100f, health + amount);
        }

        public bool SpendEnergy(float amount)
        {
            if (amount <= 0f) return true;
            if (energy < amount) return false;
            energy -= amount;
            return true;
        }

        public void Consume(float nutrition, float hydration, float energyRestore = 0f)
        {
            hunger = Mathf.Clamp(hunger + nutrition, 0f, 100f);
            thirst = Mathf.Clamp(thirst + hydration, 0f, 100f);
            energy = Mathf.Clamp(energy + energyRestore, 0f, 100f);
        }

        public void SetWetness(float value)
        {
            wetness = Mathf.Clamp(value, 0f, 100f);
        }

        public void SetBodyTemperature(float celsius)
        {
            bodyTemperatureC = Mathf.Clamp(celsius, 25f, 45f);
        }

        public SurvivalSnapshot Capture()
        {
            return new SurvivalSnapshot
            {
                health = health,
                hunger = hunger,
                thirst = thirst,
                energy = energy,
                bodyTemperatureC = bodyTemperatureC,
                wetness = wetness
            };
        }

        public void Restore(SurvivalSnapshot snapshot)
        {
            if (snapshot == null) return;
            health = Mathf.Clamp(snapshot.health, 0f, 100f);
            hunger = Mathf.Clamp(snapshot.hunger, 0f, 100f);
            thirst = Mathf.Clamp(snapshot.thirst, 0f, 100f);
            energy = Mathf.Clamp(snapshot.energy, 0f, 100f);
            bodyTemperatureC = Mathf.Clamp(snapshot.bodyTemperatureC, 25f, 45f);
            wetness = Mathf.Clamp(snapshot.wetness, 0f, 100f);
        }
    }
}