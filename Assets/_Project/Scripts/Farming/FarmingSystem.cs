using System;
using System.Collections.Generic;
using UnityEngine;
using WildForge.Items;
using WildForge.World;

namespace WildForge.Farming
{
    [Serializable]
    public sealed class FarmPlotSnapshot
    {
        public Vector3 position;
        public string cropId;
        public float growth;
        public float lastUpdate;
        public float wateredUntil;
        public int fertilizer;
        public bool sick;
    }

    [Serializable]
    public sealed class FarmingSnapshot
    {
        public List<FarmPlotSnapshot> plots = new();
    }

    // Runtime farming loop: till, plant, water, fertilize, grow, harvest and save.
    public sealed class FarmingSystem : MonoBehaviour
    {
        public PlayerInventory inventory;
        public WorldClock clock;
        public float interactionRange = 3.2f;
        private readonly List<FarmPlotSnapshot> plots = new();
        private readonly Dictionary<FarmPlotSnapshot, GameObject> visuals = new();
        private float stepTimer;
        private static readonly string[] Seasons = { "spring", "summer", "autumn", "winter" };

        private float GameTime => clock != null ? clock.ElapsedGameSeconds : Time.time;
        private float DayLength => clock != null ? clock.realSecondsPerGameDay : 1200f;
        private string CurrentSeason => Seasons[((Mathf.Max(1, clock != null ? clock.dayNumber : 1) - 1) / 28) % 4];

        private void Awake()
        {
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (clock == null) clock = FindFirstObjectByType<WorldClock>();
        }

        private void Update()
        {
            stepTimer += Time.deltaTime;
            if (stepTimer < 2f) return;
            var elapsed = stepTimer;
            stepTimer = 0f;
            foreach (var plot in plots) UpdatePlot(plot, elapsed);
        }

        public bool TryInteract(RaycastHit hit, out string message)
        {
            message = null;
            if (inventory == null) return false;
            var plotObject = hit.collider.GetComponentInParent<FarmPlotMarker>();
            if (plotObject != null)
            {
                var plot = plotObject.Data;
                if (plot == null) return false;
                if (string.IsNullOrEmpty(plot.cropId))
                {
                    var seed = FindSeed();
                    if (seed != null)
                    {
                        var cropId = seed.itemId.Substring(5);
                        var definition = LegacyCropCatalog.Get(cropId);
                        if (definition == null) { message = "Bu tohum tanınmıyor."; return true; }
                        if (Array.IndexOf(definition.Seasons, CurrentSeason) < 0)
                        { message = "Bu bitki bu mevsimde yetişmez."; return true; }
                        if (!inventory.Remove(seed.itemId, 1)) return true;
                        plot.cropId = cropId; plot.growth = 0f; plot.lastUpdate = GameTime; plot.sick = false;
                        RefreshVisual(plot); message = definition.DisplayName + " ekildi."; return true;
                    }
                    if (inventory.Has("manure", 1))
                    { if (plot.fertilizer < 3 && inventory.Remove("manure", 1)) plot.fertilizer += 2; message = "Tarla gübrelendi."; return true; }
                    if (inventory.Has("bowl_water", 1) || inventory.Has("boiled_water", 1))
                    { Water(plot); message = "Tarla sulandı."; return true; }
                    message = "Ekmek için tohum gerekli."; return true;
                }
                var crop = LegacyCropCatalog.Get(plot.cropId);
                if (crop == null) return true;
                if (plot.growth < 1f) { message = crop.DisplayName + " büyüyor: %" + Mathf.RoundToInt(plot.growth * 100f); return true; }
                var amount = UnityEngine.Random.Range(crop.MinimumYield, crop.MaximumYield + 1) + (plot.fertilizer > 0 ? 1 : 0);
                if (plot.sick) amount = Mathf.Max(1, amount / 2);
                if (!inventory.CanAdd(crop.HarvestItemId, amount)) { message = "Envanter dolu."; return true; }
                inventory.Add(crop.HarvestItemId, amount);
                var seedChance = crop.RegrowFraction > 0f ? .35f : .85f;
                if (UnityEngine.Random.value < seedChance)
                    inventory.Add("seed_" + crop.Id, UnityEngine.Random.value < .3f ? 2 : 1);
                plot.fertilizer = Mathf.Max(0, plot.fertilizer - 1);
                if (crop.RegrowFraction > 0f) plot.growth = crop.RegrowFraction;
                else { plot.cropId = null; plot.growth = 0f; }
                plot.lastUpdate = GameTime; RefreshVisual(plot);
                message = crop.DisplayName + " hasat edildi: " + amount; return true;
            }

            var ground = hit.collider.gameObject;
            if (ground.GetComponentInParent<FarmPlotMarker>() != null) return false;
            var position = hit.point;
            position.x = Mathf.Round(position.x * 2f) / 2f;
            position.z = Mathf.Round(position.z * 2f) / 2f;
            position.y += .035f;
            foreach (var existing in plots)
                if ((existing.position - position).sqrMagnitude < .16f) { message = "Burada zaten tarla var."; return true; }
            var data = new FarmPlotSnapshot { position = position, lastUpdate = GameTime };
            plots.Add(data); CreateVisual(data); message = "Tarla hazırlandı."; return true;
        }

        private ItemStack FindSeed()
        {
            foreach (var stack in inventory.slots)
                if (stack != null && stack.itemId != null && stack.itemId.StartsWith("seed_") && stack.quantity > 0)
                    return stack;
            return null;
        }

        private void Water(FarmPlotSnapshot plot)
        {
            if (inventory.Has("bowl_water", 1)) { inventory.Remove("bowl_water", 1); inventory.Add("wooden_bowl", 1); }
            else if (inventory.Has("boiled_water", 1)) { inventory.Remove("boiled_water", 1); inventory.Add("wooden_bowl", 1); }
            plot.wateredUntil = GameTime + DayLength * .5f;
        }

        private void UpdatePlot(FarmPlotSnapshot plot, float elapsed)
        {
            if (string.IsNullOrEmpty(plot.cropId)) return;
            var crop = LegacyCropCatalog.Get(plot.cropId);
            if (crop == null) return;
            var now = GameTime;
            var delta = Mathf.Max(0f, now - plot.lastUpdate);
            plot.lastUpdate = now;
            if (delta <= 0f || Array.IndexOf(crop.Seasons, CurrentSeason) < 0) return;
            var watered = plot.wateredUntil >= now;
            var rate = 1f / (Mathf.Max(.1f, crop.GrowthDays) * DayLength);
            rate *= watered ? 1f : .2f;
            rate *= plot.fertilizer > 0 ? 1.5f : 1f;
            rate *= plot.sick ? .3f : 1f;
            plot.growth = Mathf.Min(1f, plot.growth + rate * delta);
            if (!watered && plot.growth < 1f && UnityEngine.Random.value < .0025f * delta)
                plot.sick = true;
            RefreshVisual(plot);
        }

        private void CreateVisual(FarmPlotSnapshot data)
        {
            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "FarmPlot";
            root.transform.position = data.position;
            root.transform.localScale = new Vector3(.48f, .07f, .48f);
            root.GetComponent<Renderer>().material.color = new Color(.32f, .19f, .1f);
            var marker = root.AddComponent<FarmPlotMarker>(); marker.Data = data;
            visuals[data] = root;
            RefreshVisual(data);
        }

        private void RefreshVisual(FarmPlotSnapshot data)
        {
            if (!visuals.TryGetValue(data, out var root) || root == null) return;
            var renderer = root.GetComponent<Renderer>();
            if (string.IsNullOrEmpty(data.cropId)) renderer.material.color = new Color(.32f, .19f, .1f);
            else if (data.growth >= 1f) renderer.material.color = new Color(.83f, .68f, .22f);
            else renderer.material.color = Color.Lerp(new Color(.35f, .24f, .12f), new Color(.25f, .62f, .22f), data.growth);
            // The plot is a thin scaled cube; crop geometry lives in world space
            // so its height is not flattened by the soil transform.
            string visualKey = string.IsNullOrEmpty(data.cropId) ? "" : data.cropId + (data.growth >= 1f ? ":mature" : ":growing");
            var marker = root.GetComponent<FarmPlotMarker>();
            if (marker.VisualKey == visualKey) return;
            marker.VisualKey = visualKey;
            var old = root.transform.Find("CropVisual");
            if (old != null) Destroy(old.gameObject);
            if (string.IsNullOrEmpty(data.cropId)) return;
            var cropRoot = new GameObject("CropVisual");
            cropRoot.transform.SetParent(root.transform, false);
            cropRoot.transform.localPosition = new Vector3(0, .5f, 0);
            float height = .07f + .22f * Mathf.Clamp01(data.growth);
            for (int i = 0; i < 3; i++)
            {
                var stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stem.name = "CropStem";
                stem.transform.SetParent(cropRoot.transform, false);
                stem.transform.localPosition = new Vector3((i-1)*.52f, height/.07f*.5f, 0);
                stem.transform.localScale = new Vector3(.10f, height/.07f*.5f, .10f);
                var col = stem.GetComponent<Collider>();
                if (col != null) { col.enabled = false; Destroy(col); }
                stem.GetComponent<Renderer>().material.color = new Color(.22f,.48f,.15f);
                if (data.growth >= 1f)
                {
                    var fruit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    fruit.name = "Harvest";
                    fruit.transform.SetParent(cropRoot.transform, false);
                    fruit.transform.localPosition = new Vector3((i-1)*.52f, height/.07f, 0);
                    fruit.transform.localScale = new Vector3(.24f, 1.2f, .24f);
                    var fc = fruit.GetComponent<Collider>();
                    if (fc != null) { fc.enabled = false; Destroy(fc); }
                    fruit.GetComponent<Renderer>().material.color = new Color(.88f,.61f,.19f);
                }
            }
        }

        public FarmingSnapshot Capture()
        {
            var snapshot = new FarmingSnapshot();
            foreach (var p in plots) snapshot.plots.Add(new FarmPlotSnapshot { position=p.position, cropId=p.cropId,
                growth=p.growth, lastUpdate=p.lastUpdate, wateredUntil=p.wateredUntil, fertilizer=p.fertilizer, sick=p.sick });
            return snapshot;
        }

        public void Restore(FarmingSnapshot snapshot)
        {
            foreach (var visual in visuals.Values) if (visual != null) Destroy(visual);
            visuals.Clear(); plots.Clear();
            if (snapshot == null || snapshot.plots == null) return;
            foreach (var p in snapshot.plots)
            {
                if (p == null) continue;
                plots.Add(p); CreateVisual(p);
            }
        }
    }

    public sealed class FarmPlotMarker : MonoBehaviour
    {
        public FarmPlotSnapshot Data;
        public string VisualKey;
    }
}