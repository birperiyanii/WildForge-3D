using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildForge.World
{
    // Surface biome identities are ported from WildForge-Survival v1.0.0.3.3.
    public enum SurfaceBiomeId
    {
        GreenForest, Meadow, DenseForest, AutumnForest, Desert, SnowyForest, SnowyMountains,
        Swamp, RockyMountains, TropicalForest, Savanna, Tundra, Volcanic, MushroomForest,
        AncientForest, LuminousForest, Ashlands, BlossomValley, RedCanyon, CoralShores,
        DeepMire, ForgottenRuins, WaterfallValley, StarfallFields
    }

    [CreateAssetMenu(menuName = "WildForge/World/Biome Definition", fileName = "Biome_")]
    public sealed class BiomeDefinition : ScriptableObject
    {
        [SerializeField] private SurfaceBiomeId id;
        [SerializeField] private string displayName;
        [SerializeField, Min(0f)] private float selectionWeight = 1f;
        [SerializeField] private Vector3 climateCenter = new Vector3(.5f,.5f,.5f);
        [SerializeField] private bool special;
        [SerializeField] private int introducedRevision;
        [SerializeField] private Color mapColor = Color.green;

        public SurfaceBiomeId Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id.ToString() : displayName;
        public float SelectionWeight => Mathf.Max(0f, selectionWeight);
        public Vector3 ClimateCenter => climateCenter;
        public bool IsSpecial => special;
        public int IntroducedRevision => introducedRevision;
        public Color MapColor => mapColor;

        internal void ConfigureRuntime(SurfaceBiomeId biomeId, string name, Vector3 climate, float weight,
            bool isSpecial, int revision, Color color)
        {
            id = biomeId;
            displayName = name;
            climateCenter = climate;
            selectionWeight = weight;
            special = isSpecial;
            introducedRevision = revision;
            mapColor = color;
        }
    }

    [CreateAssetMenu(menuName = "WildForge/World/Biome Catalog", fileName = "BiomeCatalog")]
    public sealed class BiomeCatalog : ScriptableObject
    {
        private const float RareGate = .66f;
        [SerializeField] private List<BiomeDefinition> surfaceBiomes = new List<BiomeDefinition>();
        [NonSerialized] private bool _ownsRuntimeDefinitions;
        public IReadOnlyList<BiomeDefinition> SurfaceBiomes => surfaceBiomes;

        public static BiomeCatalog CreateRuntimeDefaults()
        {
            var catalog = CreateInstance<BiomeCatalog>();
            catalog.name = "Runtime Biome Catalog";
            catalog.hideFlags = HideFlags.DontSave;
            catalog._ownsRuntimeDefinitions = true;
            catalog.surfaceBiomes = new List<BiomeDefinition>();
            foreach (SurfaceBiomeId id in Enum.GetValues(typeof(SurfaceBiomeId)))
            {
                GetDefaults(id, out var name, out var climate, out var weight, out var special,
                    out var revision, out var color);
                var definition = CreateInstance<BiomeDefinition>();
                definition.name = "RuntimeBiome_" + id;
                definition.hideFlags = HideFlags.DontSave;
                definition.ConfigureRuntime(id, name, climate, weight, special, revision, color);
                catalog.surfaceBiomes.Add(definition);
            }
            return catalog;
        }

        private static Color RGB(int r,int g,int b) => new Color(r/255f,g/255f,b/255f,1f);

        private static void GetDefaults(SurfaceBiomeId id, out string name, out Vector3 climate,
            out float weight, out bool special, out int revision, out Color color)
        {
            name=id.ToString(); climate=new Vector3(.5f,.5f,.5f); weight=1f; special=false; revision=9;
            color=RGB(74,134,60);
            switch(id)
            {
                case SurfaceBiomeId.GreenForest: name="Yeşil Orman"; climate=new Vector3(.50f,.58f,.50f); weight=1.35f; revision=0; color=RGB(74,134,60); break;
                case SurfaceBiomeId.Meadow: name="Çayır"; climate=new Vector3(.58f,.40f,.46f); revision=1; color=RGB(122,170,74); break;
                case SurfaceBiomeId.DenseForest: name="Sık Orman"; climate=new Vector3(.45f,.80f,.52f); revision=1; color=RGB(34,82,40); break;
                case SurfaceBiomeId.AutumnForest: name="Sonbahar Ormanı"; climate=new Vector3(.33f,.50f,.52f); revision=1; color=RGB(196,112,46); break;
                case SurfaceBiomeId.Desert: name="Çöl"; climate=new Vector3(.88f,.12f,.48f); weight=1.1f; revision=2; color=RGB(222,190,120); break;
                case SurfaceBiomeId.SnowyForest: name="Karlı Orman"; climate=new Vector3(.12f,.58f,.52f); weight=.85f; revision=2; color=RGB(226,236,240); break;
                case SurfaceBiomeId.SnowyMountains: name="Karlı Dağlar"; climate=new Vector3(.10f,.40f,.82f); weight=.8f; revision=2; color=RGB(200,212,226); break;
                case SurfaceBiomeId.Swamp: name="Bataklık"; climate=new Vector3(.62f,.95f,.40f); weight=.85f; revision=3; color=RGB(84,104,62); break;
                case SurfaceBiomeId.RockyMountains: name="Kayalık Dağlar"; climate=new Vector3(.45f,.30f,.82f); weight=.8f; revision=3; color=RGB(138,128,112); break;
                case SurfaceBiomeId.TropicalForest: name="Tropikal Orman"; climate=new Vector3(.90f,.85f,.46f); weight=.9f; revision=3; color=RGB(36,126,62); break;
                case SurfaceBiomeId.Savanna: name="Savan"; climate=new Vector3(.78f,.30f,.46f); weight=.8f; color=RGB(196,176,96); break;
                case SurfaceBiomeId.Tundra: name="Tundra"; climate=new Vector3(.06f,.25f,.50f); weight=.7f; color=RGB(170,180,160); break;
                case SurfaceBiomeId.Volcanic: name="Volkanik Bölge"; climate=new Vector3(.95f,.15f,.70f); weight=.12f; special=true; revision=4; color=RGB(60,46,44); break;
                case SurfaceBiomeId.MushroomForest: name="Mantar Ormanı"; climate=new Vector3(.55f,.92f,.45f); weight=.12f; special=true; revision=4; color=RGB(120,70,140); break;
                case SurfaceBiomeId.AncientForest: name="Kadim Orman"; climate=new Vector3(.45f,.82f,.52f); weight=.12f; special=true; color=RGB(30,70,34); break;
                case SurfaceBiomeId.LuminousForest: name="Işıltılı Orman"; climate=new Vector3(.50f,.75f,.50f); weight=.12f; special=true; color=RGB(60,110,120); break;
                case SurfaceBiomeId.Ashlands: name="Kül Diyarı"; climate=new Vector3(.90f,.20f,.62f); weight=.12f; special=true; color=RGB(80,72,70); break;
                case SurfaceBiomeId.BlossomValley: name="Çiçek Vadisi"; climate=new Vector3(.55f,.65f,.48f); weight=.12f; special=true; color=RGB(150,190,110); break;
                case SurfaceBiomeId.RedCanyon: name="Kızıl Kanyon"; climate=new Vector3(.88f,.22f,.64f); weight=.12f; special=true; color=RGB(170,90,60); break;
                case SurfaceBiomeId.CoralShores: name="Mercan Kıyıları"; climate=new Vector3(.80f,.70f,.36f); weight=.12f; special=true; color=RGB(220,200,140); break;
                case SurfaceBiomeId.DeepMire: name="Derin Bataklık"; climate=new Vector3(.62f,.98f,.38f); weight=.12f; special=true; color=RGB(60,76,48); break;
                case SurfaceBiomeId.ForgottenRuins: name="Unutulmuş Harabeler"; climate=new Vector3(.50f,.45f,.55f); weight=.12f; special=true; color=RGB(140,130,110); break;
                case SurfaceBiomeId.WaterfallValley: name="Şelale Vadisi"; climate=new Vector3(.50f,.70f,.60f); weight=.12f; special=true; color=RGB(70,140,110); break;
                case SurfaceBiomeId.StarfallFields: name="Yıldız Düşen Ovalar"; climate=new Vector3(.40f,.35f,.50f); weight=.12f; special=true; color=RGB(90,100,150); break;
            }
        }

        public bool Validate(out string error)
        {
            var ids=new HashSet<SurfaceBiomeId>();
            foreach(var biome in surfaceBiomes)
            {
                if(biome==null){error="Biome catalog contains an empty entry.";return false;}
                if(!ids.Add(biome.Id)){error="Biome catalog contains duplicate id: "+biome.Id;return false;}
            }
            if(surfaceBiomes.Count!=24){error="Legacy biome parity requires exactly 24 surface biomes.";return false;}
            error=null;return true;
        }

        public BiomeDefinition Select(float temperature,float moisture,float elevation,float rare,
            int worldSeed,int sampleX,int sampleZ)
        {
            BiomeDefinition best=null;
            var bestDistance=float.MaxValue;
            foreach(var biome in surfaceBiomes)
            {
                if(biome==null || (biome.IsSpecial && rare<RareGate)) continue;
                var delta=new Vector3(temperature,moisture,elevation)-biome.ClimateCenter;
                var distance=(delta.x*delta.x+delta.y*delta.y+1.5f*delta.z*delta.z)/biome.SelectionWeight;
                if(biome.IsSpecial) distance/=6f;
                if(distance<bestDistance){bestDistance=distance;best=biome;}
            }
            return best;
        }

        private void OnDestroy()
        {
            if(!_ownsRuntimeDefinitions || surfaceBiomes==null)return;
            foreach(var biome in surfaceBiomes) if(biome!=null) Destroy(biome);
        }
    }
}
