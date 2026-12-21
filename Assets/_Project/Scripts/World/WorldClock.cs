using System;
using UnityEngine;

namespace WildForge.World
{
    [Serializable]
    public sealed class WorldClockSnapshot
    {
        public int dayNumber = 1;
        public float hour = 8f;
    }

    [DefaultExecutionOrder(-50)]
    public sealed class WorldClock : MonoBehaviour
    {
        [Min(60f)] public float realSecondsPerGameDay = 1200f;
        [Min(0f)] public float timeScale = 1f;
        [Min(1)] public int dayNumber = 1;
        [Range(0f, 24f)] public float hour = 8f;
        public Light sun;

        public float NormalizedTime => hour / 24f;
        public float ElapsedGameSeconds => Mathf.Max(0, dayNumber - 1) * realSecondsPerGameDay + hour / 24f * realSecondsPerGameDay;
        public string TimeLabel => $"{Mathf.FloorToInt(hour):00}:{Mathf.FloorToInt((hour % 1f) * 60f):00}";

        private void Update()
        {
            if (realSecondsPerGameDay <= 0f) return;
            hour += 24f * timeScale * Time.deltaTime / realSecondsPerGameDay;
            while (hour >= 24f)
            {
                hour -= 24f;
                dayNumber++;
            }
            UpdateLighting();
        }

        private void UpdateLighting()
        {
            var daylight = Mathf.Clamp01(Mathf.Sin((hour - 6f) / 12f * Mathf.PI));
            if (sun != null)
            {
                var elevation = (hour - 6f) / 24f * 360f;
                sun.transform.rotation = Quaternion.Euler(elevation, 170f, 0f);
                sun.intensity = Mathf.Lerp(0.025f, 1.15f, daylight);
            }
            RenderSettings.ambientLight = Color.Lerp(
                new Color(0.035f, 0.045f, 0.09f),
                new Color(0.58f, 0.61f, 0.66f),
                daylight
            );
        }

        public WorldClockSnapshot Capture()
        {
            return new WorldClockSnapshot { dayNumber = dayNumber, hour = hour };
        }

        public void Restore(WorldClockSnapshot snapshot)
        {
            if (snapshot == null) return;
            dayNumber = Mathf.Max(1, snapshot.dayNumber);
            hour = Mathf.Repeat(snapshot.hour, 24f);
            UpdateLighting();
        }
    }
}