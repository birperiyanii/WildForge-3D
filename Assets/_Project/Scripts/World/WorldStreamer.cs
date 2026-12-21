using System;
using System.Collections.Generic;
using WildForge.Interaction;
using UnityEngine;

namespace WildForge.World
{
    [Serializable]
    public sealed class ResourceRegrowSnapshot
    {
        public string resourceId;
        public string sourceKind;
        public int tileX;
        public int tileZ;
        public float dueGameSeconds;
    }

    public sealed class WorldStreamer : MonoBehaviour
    {
        [Header("Streaming")]
        [Min(8)] public int chunkSize = 24;
        [Range(8, 64)] public int resolution = 24;
        [Range(1, 6)] public int viewRadius = 2;
        [Min(0.001f)] public float noiseScale = 0.035f;
        public int worldSeed = 20261221;
        public Transform target;
        public WorldClock worldClock;

        [Header("Biomes")]
        public BiomeCatalog biomeCatalog;
        [Min(16f)] public float biomeRegionSize = 96f;
        [Min(0.0001f)] public float climateNoiseScale = 0.0014f;

        private readonly Dictionary<Vector2Int, GameObject> _loaded = new();
        private readonly Dictionary<Vector2Int, BiomeDefinition> _biomeCache = new();
        private readonly HashSet<string> _depletedResourceIds = new();
        private readonly List<ResourceRegrowSnapshot> _resourceRegrowth = new();
        private Material _terrainMaterial;
        private BiomeCatalog _runtimeBiomeCatalog;
        private MaterialPropertyBlock _propertyBlock;
        private bool _ownsRuntimeCatalog;
        private Vector2Int _lastCenter = new(int.MinValue, int.MinValue);
        private int _seedElevation, _seedMoisture, _seedContinent, _seedRiver, _seedTemperature;
        private int _seedRare, _seedHumidity, _seedBiomeJitter, _seedOasis, _seedCliff, _seedPass, _seedObjects;
        private float TileSize => chunkSize / 16f;

        private void Awake()
        {
            var shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            _terrainMaterial = new Material(shader) { name = "Runtime Terrain Material", color = Color.white };
            _propertyBlock = new MaterialPropertyBlock();
            if (worldClock == null) worldClock = FindObjectOfType<WorldClock>();
            RebuildSeedStreams();

            if (biomeCatalog == null)
            {
                _runtimeBiomeCatalog = BiomeCatalog.CreateRuntimeDefaults();
                biomeCatalog = _runtimeBiomeCatalog;
                _ownsRuntimeCatalog = true;
            }
        }

        private void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null) target = player.transform;
            }
            RefreshChunks(true);
        }

        private void Update()
        {
            ProcessResourceRegrowth();
            if (target != null && WorldToChunk(target.position) != _lastCenter) RefreshChunks(false);
        }

        public float GetSurfaceHeight(float worldX, float worldZ)
        {
            var elevation = GetElevation(worldX / TileSize, worldZ / TileSize);
            return (elevation - 0.36f) * 20f;
        }

        public bool IsResourceDepleted(string resourceId) => !string.IsNullOrEmpty(resourceId) && _depletedResourceIds.Contains(resourceId);

        public void MarkResourceDepleted(string resourceId)
        {
            if (!string.IsNullOrEmpty(resourceId)) _depletedResourceIds.Add(resourceId);
        }

        public void MarkResourceDepleted(string resourceId, string sourceKind, float regrowSeconds, Vector3 position)
        {
            if (string.IsNullOrEmpty(resourceId)) return;
            _depletedResourceIds.Add(resourceId);
            if (regrowSeconds <= 0f) return;
            var tileX = Mathf.FloorToInt(position.x / TileSize);
            var tileZ = Mathf.FloorToInt(position.z / TileSize);
            _resourceRegrowth.RemoveAll(entry => entry.resourceId == resourceId);
            _resourceRegrowth.Add(new ResourceRegrowSnapshot
            {
                resourceId = resourceId,
                sourceKind = sourceKind,
                tileX = tileX,
                tileZ = tileZ,
                dueGameSeconds = CurrentGameTime + regrowSeconds
            });
        }

        private float CurrentGameTime => worldClock != null ? worldClock.ElapsedGameSeconds : Time.time;

        public List<string> CaptureDepletedResources() => new List<string>(_depletedResourceIds);
        public List<ResourceRegrowSnapshot> CaptureResourceRegrowth()
        {
            var copy = new List<ResourceRegrowSnapshot>();
            foreach (var entry in _resourceRegrowth)
                copy.Add(new ResourceRegrowSnapshot { resourceId=entry.resourceId, sourceKind=entry.sourceKind,
                    tileX=entry.tileX, tileZ=entry.tileZ, dueGameSeconds=entry.dueGameSeconds });
            return copy;
        }

        public void RestoreDepletedResources(List<string> resourceIds)
        {
            _depletedResourceIds.Clear();
            if (resourceIds != null)
                foreach (var id in resourceIds)
                    if (!string.IsNullOrWhiteSpace(id)) _depletedResourceIds.Add(id);
        }

        public void RestoreResourceRegrowth(List<ResourceRegrowSnapshot> entries)
        {
            _resourceRegrowth.Clear();
            if (entries == null) return;
            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.resourceId)) continue;
                if (entry.dueGameSeconds <= CurrentGameTime)
                {
                    _depletedResourceIds.Remove(entry.resourceId);
                    continue;
                }
                _depletedResourceIds.Add(entry.resourceId);
                _resourceRegrowth.Add(new ResourceRegrowSnapshot { resourceId=entry.resourceId, sourceKind=entry.sourceKind,
                    tileX=entry.tileX, tileZ=entry.tileZ, dueGameSeconds=entry.dueGameSeconds });
            }
        }

        private void ProcessResourceRegrowth()
        {
            for (var i = _resourceRegrowth.Count - 1; i >= 0; i--)
            {
                var entry = _resourceRegrowth[i];
                if (CurrentGameTime < entry.dueGameSeconds) continue;
                _depletedResourceIds.Remove(entry.resourceId);
                _resourceRegrowth.RemoveAt(i);
                if (target != null)
                {
                    var resourcePosition = new Vector3((entry.tileX + .5f) * TileSize, 0f, (entry.tileZ + .5f) * TileSize);
                    var playerPosition = target.position; playerPosition.y = 0f;
                    if ((playerPosition - resourcePosition).sqrMagnitude < TileSize * TileSize)
                    {
                        entry.dueGameSeconds = CurrentGameTime + 30f;
                        _resourceRegrowth.Add(entry);
                        _depletedResourceIds.Add(entry.resourceId);
                        continue;
                    }
                }
                var chunkCoordinate = new Vector2Int(entry.tileX >> 4, entry.tileZ >> 4);
                if (_loaded.TryGetValue(chunkCoordinate, out var chunk) && chunk != null)
                    SpawnResourceAtTile(chunk.transform, entry.tileX, entry.tileZ);
            }
        }

        private void SpawnResourceAtTile(Transform parent, int tileX, int tileZ)
        {
            var worldX = (tileX + .5f) * TileSize;
            var worldZ = (tileZ + .5f) * TileSize;
            var biome = GetBiomeAt(worldX, worldZ);
            if (biome == null) return;
            var ground = GetLegacyGroundType(biome.Id, worldX, worldZ);
            var roll = LegacyWorldNoise.Hash2(_seedObjects, tileX, tileZ);
            if (!LegacyBiomeContentCatalog.TryPick(biome.Id, ground, roll, out var kind)) return;
            var randomSeed = unchecked((int)(roll * 2147483647f));
            SpawnLegacyFlora(parent, worldX, worldZ, kind, "g:" + tileX + ":" + tileZ, new System.Random(randomSeed));
        }

        public BiomeDefinition GetBiomeAt(float worldX, float worldZ)
        {
            if (biomeCatalog == null) return null;
            var tileX = Mathf.FloorToInt(worldX / TileSize);
            var tileZ = Mathf.FloorToInt(worldZ / TileSize);
            var jitter = Mathf.FloorToInt(LegacyWorldNoise.Hash2(_seedBiomeJitter, tileX, tileZ) * 25f);
            var cellX = (tileX + jitter % 5 - 2) >> 2;
            var cellZ = (tileZ + jitter / 5 - 2) >> 2;
            var key = new Vector2Int(cellX, cellZ);
            if (_biomeCache.TryGetValue(key, out var cached)) return cached;
            if (_biomeCache.Count > 30000) _biomeCache.Clear();
            var sampleX = cellX * 4 + 2;
            var sampleZ = cellZ * 4 + 2;
            var temperature = LegacyWorldNoise.Stretch(LegacyWorldNoise.Fbm(_seedTemperature, sampleX, sampleZ, 320f, 2));
            var moisture = LegacyWorldNoise.Stretch(LegacyWorldNoise.Fbm(_seedHumidity, sampleX, sampleZ, 260f, 2));
            var elevation = LegacyWorldNoise.Stretch(LegacyWorldNoise.Fbm(_seedContinent, sampleX, sampleZ, 240f, 3));
            var rare = LegacyWorldNoise.Stretch(LegacyWorldNoise.Fbm(_seedRare, sampleX, sampleZ, 180f, 2));
            var distanceFromOrigin = Mathf.Sqrt(sampleX * sampleX + sampleZ * sampleZ);
            if (distanceFromOrigin < 260f)
            {
                var calm = Mathf.Clamp01((260f - distanceFromOrigin) / 170f);
                calm = calm * calm * (3f - 2f * calm);
                temperature = Mathf.Lerp(temperature, .50f, calm);
                moisture = Mathf.Lerp(moisture, .58f, calm);
                elevation = Mathf.Lerp(elevation, .50f, calm);
                rare *= 1f - calm;
            }
            var biome = biomeCatalog.Select(temperature, moisture, elevation, rare, worldSeed, cellX, cellZ);
            if (biome != null) _biomeCache[key] = biome;
            return biome;
        }

        public void SetWorldSeed(int seed)
        {
            if (worldSeed == seed) return;
            worldSeed = seed;
            RebuildSeedStreams();
            _biomeCache.Clear();
            _depletedResourceIds.Clear();
            _resourceRegrowth.Clear();
            if (_loaded.Count > 0)
            {
                foreach (var pair in _loaded)
                {
                    var filter = pair.Value != null ? pair.Value.GetComponent<MeshFilter>() : null;
                    if (filter != null && filter.sharedMesh != null) Destroy(filter.sharedMesh);
                    if (pair.Value != null) Destroy(pair.Value);
                }
                _loaded.Clear();
                _lastCenter = new Vector2Int(int.MinValue, int.MinValue);
                RefreshChunks(true);
            }
        }

        private void RebuildSeedStreams()
        {
            _seedElevation = LegacyWorldNoise.DeriveSeed(worldSeed, "elev");
            _seedMoisture = LegacyWorldNoise.DeriveSeed(worldSeed, "moist");
            _seedContinent = LegacyWorldNoise.DeriveSeed(worldSeed, "continent");
            _seedRiver = LegacyWorldNoise.DeriveSeed(worldSeed, "river");
            _seedTemperature = LegacyWorldNoise.DeriveSeed(worldSeed, "temperature");
            _seedRare = LegacyWorldNoise.DeriveSeed(worldSeed, "rare");
            _seedHumidity = LegacyWorldNoise.DeriveSeed(worldSeed, "humidity");
            _seedBiomeJitter = LegacyWorldNoise.DeriveSeed(worldSeed, "biome-jitter");
            _seedOasis = LegacyWorldNoise.DeriveSeed(worldSeed, "oasis");
            _seedCliff = LegacyWorldNoise.DeriveSeed(worldSeed, "cliff");
            _seedPass = LegacyWorldNoise.DeriveSeed(worldSeed, "pass");
            _seedObjects = LegacyWorldNoise.DeriveSeed(worldSeed, "objects");
        }

        private float GetElevation(float tileX, float tileZ)
        {
            var local = LegacyWorldNoise.Fbm(_seedElevation, tileX, tileZ, 34f, 4);
            var continent = LegacyWorldNoise.Fbm(_seedContinent, tileX, tileZ, 240f, 3);
            return local * .55f + continent * .65f - .10f;
        }

        private Vector2Int WorldToChunk(Vector3 position) =>
            new(Mathf.FloorToInt(position.x / chunkSize), Mathf.FloorToInt(position.z / chunkSize));

        private void RefreshChunks(bool force)
        {
            if (target == null) return;
            var center = WorldToChunk(target.position);
            if (!force && center == _lastCenter) return;
            _lastCenter = center;
            var wanted = new HashSet<Vector2Int>();
            for (var z = -viewRadius; z <= viewRadius; z++)
            for (var x = -viewRadius; x <= viewRadius; x++)
            {
                var coordinate = new Vector2Int(center.x + x, center.y + z);
                wanted.Add(coordinate);
                if (!_loaded.ContainsKey(coordinate)) CreateChunk(coordinate);
            }
            var remove = new List<Vector2Int>();
            foreach (var pair in _loaded)
                if (!wanted.Contains(pair.Key)) remove.Add(pair.Key);
            foreach (var coordinate in remove)
            {
                var chunk = _loaded[coordinate];
                var filter = chunk.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null) Destroy(filter.sharedMesh);
                var renderer = chunk.GetComponent<MeshRenderer>();
                if (renderer != null && renderer.sharedMaterial != _terrainMaterial) Destroy(renderer.sharedMaterial);
                Destroy(chunk);
                _loaded.Remove(coordinate);
            }
        }

        private void CreateChunk(Vector2Int coordinate)
        {
            var chunk = new GameObject($"Chunk_{coordinate.x}_{coordinate.y}");
            chunk.transform.SetParent(transform, false);
            chunk.transform.position = new Vector3(coordinate.x * chunkSize, 0f, coordinate.y * chunkSize);
            var filter = chunk.AddComponent<MeshFilter>();
            var renderer = chunk.AddComponent<MeshRenderer>();
            var collider = chunk.AddComponent<MeshCollider>();
            var biome = GetBiomeAt((coordinate.x + 0.5f) * chunkSize, (coordinate.y + 0.5f) * chunkSize);
            var chunkMaterial = new Material(_terrainMaterial)
            {
                name = $"TerrainMaterial_{coordinate.x}_{coordinate.y}",
                color = Color.white
            };
            renderer.sharedMaterial = chunkMaterial;
            var mesh = BuildMesh(coordinate);
            filter.sharedMesh = mesh;
            collider.sharedMesh = mesh;
            SpawnBiomeResources(coordinate, chunk);
            _loaded.Add(coordinate, chunk);
        }

        private Mesh BuildMesh(Vector2Int coordinate)
        {
            var side = resolution + 1;
            var vertices = new Vector3[side * side];
            var uvs = new Vector2[vertices.Length];
            var colors = new Color[vertices.Length];
            var triangles = new int[resolution * resolution * 6];
            var offsetX = coordinate.x * chunkSize;
            var offsetZ = coordinate.y * chunkSize;
            for (var z = 0; z <= resolution; z++)
            for (var x = 0; x <= resolution; x++)
            {
                var index = z * side + x;
                var worldX = offsetX + (float)x / resolution * chunkSize;
                var worldZ = offsetZ + (float)z / resolution * chunkSize;
                var height = GetSurfaceHeight(worldX, worldZ);
                vertices[index] = new Vector3((float)x / resolution * chunkSize, height, (float)z / resolution * chunkSize);
                uvs[index] = new Vector2((float)x / resolution, (float)z / resolution);
                var tileBiome = GetBiomeAt(worldX, worldZ);
                var ground = tileBiome == null ? LegacyGroundType.Grass : GetLegacyGroundType(tileBiome.Id, worldX, worldZ);
                colors[index] = GetGroundColor(ground);
            }
            var t = 0;
            for (var z = 0; z < resolution; z++)
            for (var x = 0; x < resolution; x++)
            {
                var a = z * side + x;
                var b = a + side;
                triangles[t++] = a; triangles[t++] = b; triangles[t++] = a + 1;
                triangles[t++] = a + 1; triangles[t++] = b; triangles[t++] = b + 1;
            }
            var mesh = new Mesh { name = $"Terrain_{coordinate.x}_{coordinate.y}" };
            mesh.indexFormat = vertices.Length > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.colors = colors;
            mesh.triangles = triangles;
            var normals = new Vector3[vertices.Length];
            var sampleStep = (float)chunkSize / resolution;
            for (var z = 0; z <= resolution; z++)
            for (var x = 0; x <= resolution; x++)
            {
                var index = z * side + x;
                var worldX = offsetX + (float)x / resolution * chunkSize;
                var worldZ = offsetZ + (float)z / resolution * chunkSize;
                var left = GetSurfaceHeight(worldX - sampleStep, worldZ);
                var right = GetSurfaceHeight(worldX + sampleStep, worldZ);
                var down = GetSurfaceHeight(worldX, worldZ - sampleStep);
                var up = GetSurfaceHeight(worldX, worldZ + sampleStep);
                normals[index] = new Vector3(left - right, sampleStep * 2f, down - up).normalized;
            }
            mesh.normals = normals;
            mesh.RecalculateBounds();
            return mesh;
        }


        private void CreateLiquidSurface(Transform parent,float x,float z,LegacyGroundType ground)
        {
            var surface=GameObject.CreatePrimitive(PrimitiveType.Cube);
            surface.name=ground==LegacyGroundType.Ice?"Ice Surface":ground==LegacyGroundType.Lava?"Lava Surface":"Water Surface";
            surface.transform.SetParent(parent,true);
            surface.transform.position=new Vector3(x,GetSurfaceHeight(x,z)+.06f,z);
            surface.transform.localScale=new Vector3(TileSize,.12f,TileSize);
            var color=ground==LegacyGroundType.DeepWater?new Color(.04f,.13f,.23f):
                ground==LegacyGroundType.Ice?new Color(.67f,.84f,.91f):
                ground==LegacyGroundType.Lava?new Color(.78f,.16f,.04f):new Color(.12f,.38f,.56f);
            ApplyColor(surface.GetComponent<Renderer>(),color);
            var collider=surface.GetComponent<Collider>();
            if(collider!=null)collider.isTrigger=true;
        }

        private static Color GetGroundColor(LegacyGroundType ground)
        {
            switch (ground)
            {
                case LegacyGroundType.DeepWater: return new Color(.08f,.19f,.30f);
                case LegacyGroundType.Water: return new Color(.20f,.43f,.56f);
                case LegacyGroundType.Ice: return new Color(.66f,.82f,.88f);
                case LegacyGroundType.Lava: return new Color(.72f,.20f,.08f);
                case LegacyGroundType.Mountain: return new Color(.43f,.42f,.39f);
                case LegacyGroundType.Cliff: return new Color(.48f,.43f,.37f);
                case LegacyGroundType.Grass: return new Color(.40f,.57f,.27f);
                case LegacyGroundType.Forest: return new Color(.24f,.39f,.22f);
                case LegacyGroundType.Meadow: return new Color(.57f,.69f,.34f);
                case LegacyGroundType.Leaves: return new Color(.60f,.38f,.18f);
                case LegacyGroundType.Moss: return new Color(.30f,.40f,.25f);
                case LegacyGroundType.Snow: return new Color(.84f,.88f,.90f);
                case LegacyGroundType.Dune: return new Color(.73f,.61f,.38f);
                case LegacyGroundType.Dry: return new Color(.57f,.47f,.28f);
                case LegacyGroundType.Mud: return new Color(.37f,.31f,.23f);
                case LegacyGroundType.Marsh: return new Color(.34f,.44f,.31f);
                case LegacyGroundType.Jungle: return new Color(.17f,.40f,.24f);
                case LegacyGroundType.Rocky: return new Color(.48f,.46f,.42f);
                case LegacyGroundType.Sand: return new Color(.78f,.70f,.53f);
                case LegacyGroundType.Basalt: return new Color(.27f,.25f,.24f);
                case LegacyGroundType.Ash: return new Color(.45f,.42f,.40f);
                case LegacyGroundType.Mycelium: return new Color(.43f,.31f,.48f);
                case LegacyGroundType.AncientFloor: return new Color(.51f,.48f,.40f);
                default: return Color.white;
            }
        }

        private void SpawnBiomeResources(Vector2Int coordinate, GameObject chunk)
        {
            const int cellsPerAxis = 16;
            var cellSize = (float)chunkSize / cellsPerAxis;
            for (var z = 0; z < cellsPerAxis; z++)
            for (var x = 0; x < cellsPerAxis; x++)
            {
                var worldX = coordinate.x * chunkSize + (x + .5f) * cellSize;
                var worldZ = coordinate.y * chunkSize + (z + .5f) * cellSize;
                var biome = GetBiomeAt(worldX, worldZ);
                if (biome == null) continue;
                var ground = GetLegacyGroundType(biome.Id, worldX, worldZ);
                if (ground == LegacyGroundType.Water || ground == LegacyGroundType.DeepWater || ground == LegacyGroundType.Ice || ground == LegacyGroundType.Lava)
                    CreateLiquidSurface(chunk.transform, worldX, worldZ, ground);
                var tileX = Mathf.FloorToInt(worldX / TileSize);
                var tileZ = Mathf.FloorToInt(worldZ / TileSize);
                var roll = LegacyWorldNoise.Hash2(_seedObjects, tileX, tileZ);
                if (!LegacyBiomeContentCatalog.TryPick(biome.Id, ground, roll, out var kind)) continue;
                var resourceId = "g:" + tileX + ":" + tileZ;
                var randomSeed = unchecked((int)(roll * 2147483647f));
                SpawnLegacyFlora(chunk.transform, worldX, worldZ, kind, resourceId, new System.Random(randomSeed));
            }
        }

        private LegacyGroundType GetLegacyGroundType(SurfaceBiomeId biome, float x, float z)
        {
            var tx = Mathf.FloorToInt(x / TileSize);
            var ty = Mathf.FloorToInt(z / TileSize);
            var local = LegacyWorldNoise.Fbm(_seedElevation, tx, ty, 34f, 4);
            var elevation = local * .55f + LegacyWorldNoise.Fbm(_seedContinent, tx, ty, 240f, 3) * .65f - .10f;
            var water = GetBiomeWaterType(biome);
            if (elevation < .30f) return LegacyGroundType.DeepWater;
            if (elevation < .335f) return water == "frozen" ? LegacyGroundType.Ice : water == "marsh" ? LegacyGroundType.Marsh : LegacyGroundType.Water;
            if (elevation < .36f) return water == "frozen" ? LegacyGroundType.Snow : water == "marsh" ? LegacyGroundType.Mud : LegacyGroundType.Sand;
            if (elevation < .66f)
            {
                var river = LegacyWorldNoise.Fbm(_seedRiver, tx, ty, 95f, 3);
                var width = .008f + Mathf.Max(0f, .62f - elevation) * .06f;
                if (Mathf.Abs(river - .5f) < width)
                    return water == "dry" ? LegacyGroundType.Dry : water == "frozen" ? LegacyGroundType.Ice :
                        water == "marsh" ? LegacyGroundType.Marsh : water == "lava" ? LegacyGroundType.Lava : LegacyGroundType.Water;
                if (Mathf.Abs(river - .5f) < width + .004f && elevation < .45f)
                    return water == "frozen" ? LegacyGroundType.Snow : water == "marsh" ? LegacyGroundType.Mud : LegacyGroundType.Sand;
            }
            if (local < .29f && elevation < .6f)
            {
                if (water == "dry")
                {
                    if (LegacyWorldNoise.Hash2(_seedOasis, tx >> 5, ty >> 5) < .35f)
                        return local < .245f ? LegacyGroundType.Water : LegacyGroundType.Grass;
                    return LegacyGroundType.Dry;
                }
                return water == "frozen" ? LegacyGroundType.Ice : water == "marsh" ? LegacyGroundType.Marsh :
                    water == "lava" ? LegacyGroundType.Lava : LegacyGroundType.Water;
            }
            if (water == "marsh" && elevation < .6f)
            {
                if (local < .43f) return LegacyGroundType.Marsh;
                if (local < .47f) return LegacyGroundType.Mud;
            }
            if (water == "ponds" && local < .315f && elevation < .6f) return LegacyGroundType.Water;

            var moist = LegacyWorldNoise.Fbm(_seedMoisture, tx, ty, 26f, 3);
            if (biome == SurfaceBiomeId.SnowyMountains)
            {
                if (elevation > .70f) return LegacyGroundType.Mountain;
                if (elevation > .6f) return moist > .6f ? LegacyGroundType.Rocky : LegacyGroundType.Snow;
                return LegacyGroundType.Snow;
            }
            if (biome == SurfaceBiomeId.RockyMountains)
            {
                if (elevation > .76f) return LegacyGroundType.Mountain;
                if (elevation > .5f && Mathf.Abs(LegacyWorldNoise.Fbm(_seedCliff, tx, ty, 40f, 2) - .5f) < .024f &&
                    LegacyWorldNoise.Fbm(_seedPass, tx, ty, 14f, 2) > .40f) return LegacyGroundType.Cliff;
                return elevation > .56f || moist > .62f ? LegacyGroundType.Rocky : LegacyGroundType.Grass;
            }
            if (biome == SurfaceBiomeId.Volcanic)
            {
                if (elevation > .78f) return LegacyGroundType.Mountain;
                if (Mathf.Abs(LegacyWorldNoise.Fbm(_seedCliff, tx, ty, 30f, 2) - .5f) < .022f) return LegacyGroundType.Lava;
                return moist > .55f ? LegacyGroundType.Ash : LegacyGroundType.Basalt;
            }
            if (elevation > .74f) return LegacyGroundType.Mountain;
            var rockyThreshold = biome == SurfaceBiomeId.DenseForest ? .70f : biome == SurfaceBiomeId.AutumnForest ? .68f : .64f;
            if (elevation > rockyThreshold) return LegacyGroundType.Rocky;
            switch (biome)
            {
                case SurfaceBiomeId.Meadow: return moist > .66f ? LegacyGroundType.Grass : LegacyGroundType.Meadow;
                case SurfaceBiomeId.DenseForest: return moist > .58f ? LegacyGroundType.Moss : moist < .30f ? LegacyGroundType.Grass : LegacyGroundType.Forest;
                case SurfaceBiomeId.AutumnForest: return moist < .32f ? LegacyGroundType.Grass : LegacyGroundType.Leaves;
                case SurfaceBiomeId.Desert: return moist > .62f ? LegacyGroundType.Sand : moist < .28f ? LegacyGroundType.Dry : LegacyGroundType.Dune;
                case SurfaceBiomeId.SnowyForest: return LegacyGroundType.Snow;
                case SurfaceBiomeId.Swamp: return moist > .4f ? LegacyGroundType.Mud : LegacyGroundType.Grass;
                case SurfaceBiomeId.TropicalForest: return moist < .3f ? LegacyGroundType.Grass : LegacyGroundType.Jungle;
                case SurfaceBiomeId.MushroomForest: return LegacyGroundType.Mycelium;
                case SurfaceBiomeId.Savanna: return moist > .6f ? LegacyGroundType.Grass : LegacyGroundType.Dry;
                case SurfaceBiomeId.Tundra: return moist > .62f ? LegacyGroundType.Grass : LegacyGroundType.Snow;
                case SurfaceBiomeId.AncientForest: return moist < .45f ? LegacyGroundType.Forest : LegacyGroundType.Moss;
                case SurfaceBiomeId.LuminousForest: return moist < .42f ? LegacyGroundType.Moss : LegacyGroundType.Mycelium;
                case SurfaceBiomeId.Ashlands: return moist > .6f ? LegacyGroundType.Basalt : LegacyGroundType.Ash;
                case SurfaceBiomeId.BlossomValley: return moist > .68f ? LegacyGroundType.Grass : LegacyGroundType.Meadow;
                case SurfaceBiomeId.RedCanyon:
                    if (elevation > .5f && Mathf.Abs(LegacyWorldNoise.Fbm(_seedCliff, tx, ty, 36f, 2) - .5f) < .03f &&
                        LegacyWorldNoise.Fbm(_seedPass, tx, ty, 14f, 2) > .38f) return LegacyGroundType.Cliff;
                    return moist > .6f ? LegacyGroundType.Rocky : moist < .3f ? LegacyGroundType.Dune : LegacyGroundType.Dry;
                case SurfaceBiomeId.CoralShores:
                    if (local < .38f && elevation < .6f) return local < .35f ? LegacyGroundType.Water : LegacyGroundType.Sand;
                    return moist < .5f ? LegacyGroundType.Sand : LegacyGroundType.Grass;
                case SurfaceBiomeId.DeepMire: return local < .5f ? LegacyGroundType.Marsh : LegacyGroundType.Mud;
                case SurfaceBiomeId.ForgottenRuins:
                    return LegacyWorldNoise.Hash2(_seedOasis + 3, tx >> 3, ty >> 3) < .45f && moist < .6f ? LegacyGroundType.AncientFloor : LegacyGroundType.Grass;
                case SurfaceBiomeId.WaterfallValley:
                    if (Mathf.Abs(LegacyWorldNoise.Fbm(_seedCliff, tx, ty, 32f, 2) - .5f) < .022f &&
                        LegacyWorldNoise.Fbm(_seedPass, tx, ty, 12f, 2) > .42f) return LegacyGroundType.Cliff;
                    return moist > .55f ? LegacyGroundType.Forest : LegacyGroundType.Grass;
                case SurfaceBiomeId.StarfallFields: return moist > .6f ? LegacyGroundType.Grass : LegacyGroundType.Meadow;
                case SurfaceBiomeId.GreenForest: return moist > .53f ? LegacyGroundType.Forest : LegacyGroundType.Grass;
                default: return moist > .53f ? LegacyGroundType.Forest : LegacyGroundType.Grass;
            }
        }

        private static string GetBiomeWaterType(SurfaceBiomeId biome)
        {
            switch (biome)
            {
                case SurfaceBiomeId.Desert:
                case SurfaceBiomeId.RedCanyon:
                case SurfaceBiomeId.Ashlands: return "dry";
                case SurfaceBiomeId.SnowyForest:
                case SurfaceBiomeId.SnowyMountains:
                case SurfaceBiomeId.Tundra: return "frozen";
                case SurfaceBiomeId.Swamp:
                case SurfaceBiomeId.DeepMire: return "marsh";
                case SurfaceBiomeId.Meadow:
                case SurfaceBiomeId.BlossomValley:
                case SurfaceBiomeId.CoralShores:
                case SurfaceBiomeId.WaterfallValley: return "ponds";
                case SurfaceBiomeId.Volcanic: return "lava";
                default: return "normal";
            }
        }

        private string ResourceId(Vector2Int coordinate, string kind, int index) =>
            $"{worldSeed}:{coordinate.x}:{coordinate.y}:{kind}:{index}";

        private void SpawnLegacyFlora(Transform parent, float x, float z, string kind, string resourceId, System.Random random)
        {
            if (IsResourceDepleted(resourceId)) return;
            switch (kind)
            {
                case "tree": CreateTree(parent,x,z,"Ağaç",kind,"wood",4,6,new Color(.30f,.19f,.10f),new Color(.18f,.42f,.16f),random,resourceId); return;
                case "oak": CreateTree(parent,x,z,"Meşe",kind,"wood",6,9,new Color(.28f,.18f,.09f),new Color(.16f,.34f,.12f),random,resourceId); return;
                case "beech": CreateTree(parent,x,z,"Kayın",kind,"wood",5,7,new Color(.34f,.24f,.15f),new Color(.30f,.48f,.20f),random,resourceId); return;
                case "maple_red": CreateTree(parent,x,z,"Kızıl Akçaağaç",kind,"wood",4,6,new Color(.34f,.22f,.12f),new Color(.72f,.18f,.08f),random,resourceId); return;
                case "maple_orange": CreateTree(parent,x,z,"Turuncu Akçaağaç",kind,"wood",4,6,new Color(.34f,.22f,.12f),new Color(.82f,.38f,.08f),random,resourceId); return;
                case "birch_yellow": CreateTree(parent,x,z,"Sarı Huş",kind,"wood",3,5,new Color(.78f,.75f,.62f),new Color(.60f,.68f,.28f),random,resourceId); return;
                case "pine_snow": CreateTree(parent,x,z,"Karlı Ladin",kind,"wood",5,7,new Color(.34f,.30f,.24f),new Color(.20f,.38f,.34f),random,resourceId); return;
                case "fir_snow": CreateTree(parent,x,z,"Karlı Köknar",kind,"wood",5,8,new Color(.34f,.30f,.24f),new Color(.16f,.32f,.28f),random,resourceId); return;
                case "swamp_tree": CreateTree(parent,x,z,"Bataklık Ağacı",kind,"wood",4,6,new Color(.20f,.22f,.13f),new Color(.24f,.34f,.17f),random,resourceId); return;
                case "jungle_tree": CreateTree(parent,x,z,"Tropikal Ağaç",kind,"wood",6,9,new Color(.30f,.20f,.10f),new Color(.08f,.35f,.13f),random,resourceId); return;
                case "palm": CreateTree(parent,x,z,"Palmiye",kind,"wood",3,6,new Color(.48f,.34f,.17f),new Color(.18f,.43f,.20f),random,resourceId); return;
                case "banana_tree": CreateTree(parent,x,z,"Muz Ağacı",kind,"banana",2,4,new Color(.42f,.30f,.15f),new Color(.28f,.48f,.14f),random,resourceId); return;
                case "dead_tree": CreateTree(parent,x,z,"Kuru Ağaç",kind,"wood",3,4,new Color(.18f,.16f,.14f),new Color(.24f,.20f,.16f),random,resourceId); return;
                case "giant_mushroom": CreateTree(parent,x,z,"Dev Mantar",kind,"mushroom",3,6,new Color(.46f,.24f,.28f),new Color(.68f,.30f,.42f),random,resourceId); return;
                case "fallen_log": CreateHarvestable(parent,x,z,kind,"wood",3,6,new Color(.28f,.18f,.10f),random,resourceId); return;
                case "rock": CreateRock(parent,x,z,kind,"stone",4,9,new Color(.43f,.44f,.46f),PrimitiveType.Sphere,random,resourceId); return;
                case "boulder": CreateRock(parent,x,z,kind,"stone",8,16,new Color(.38f,.39f,.41f),PrimitiveType.Sphere,random,resourceId); return;
                case "pebble": CreateRock(parent,x,z,kind,"stone",1,1,new Color(.52f,.53f,.54f),PrimitiveType.Sphere,random,resourceId); return;
                case "desert_rock": CreateRock(parent,x,z,kind,"stone",3,8,new Color(.72f,.57f,.34f),PrimitiveType.Sphere,random,resourceId); return;
                case "snow_rock": CreateRock(parent,x,z,kind,"stone",4,9,new Color(.62f,.72f,.78f),PrimitiveType.Sphere,random,resourceId); return;
                case "mineral_rock": CreateRock(parent,x,z,kind,"copper_ore",1,12,new Color(.55f,.38f,.22f),PrimitiveType.Sphere,random,resourceId); return;
                case "obsidian_rock": CreateRock(parent,x,z,kind,"obsidian",2,16,new Color(.15f,.12f,.16f),PrimitiveType.Sphere,random,resourceId); return;
                case "crystal_rock": CreateRock(parent,x,z,kind,"crystal_shard",2,14,new Color(.28f,.72f,.88f),PrimitiveType.Cube,random,resourceId); return;
                case "cactus": CreateHarvestable(parent,x,z,kind,"cactus_flesh",2,3,new Color(.22f,.43f,.20f),random,resourceId); return;
                case "dead_bush": CreateHarvestable(parent,x,z,kind,"fiber",1,1,new Color(.48f,.38f,.22f),random,resourceId); return;
                case "clay_deposit": CreateHarvestable(parent,x,z,kind,"clay",2,1,new Color(.58f,.38f,.26f),random,resourceId); return;
                case "ash_pile": CreateHarvestable(parent,x,z,kind,"ash",2,1,new Color(.30f,.29f,.28f),random,resourceId); return;
                case "fern": CreateHarvestable(parent,x,z,kind,"fiber",2,1,new Color(.18f,.40f,.20f),random,resourceId); return;
                case "moss_patch": CreateHarvestable(parent,x,z,kind,"moss",2,1,new Color(.24f,.44f,.22f),random,resourceId); return;
                case "flower_red": case "flower_yellow": case "flower_blue":
                    CreateHarvestable(parent,x,z,kind,"flower",1,1,kind=="flower_red"?new Color(.75f,.18f,.18f):kind=="flower_blue"?new Color(.20f,.40f,.78f):new Color(.88f,.72f,.18f),random,resourceId); return;
                case "leaf_pile": CreateHarvestable(parent,x,z,kind,"fiber",1,1,new Color(.58f,.36f,.12f),random,resourceId); return;
                case "tall_grass": case "reeds": CreateHarvestable(parent,x,z,kind,"fiber",3,1,new Color(.36f,.52f,.20f),random,resourceId); return;
                case "lily": CreateHarvestable(parent,x,z,kind,"flower",1,1,new Color(.28f,.58f,.34f),random,resourceId); return;
                case "coconut": CreateHarvestable(parent,x,z,kind,"coconut",1,1,new Color(.46f,.32f,.16f),random,resourceId); return;
                case "poison_plant": CreateHarvestable(parent,x,z,kind,"poison_herb",1,1,new Color(.38f,.24f,.42f),random,resourceId); return;
                case "winter_bush": case "fruit_bush": case "bush":
                    CreateForage(parent,x,z,kind,kind=="winter_bush"?"winter_berry":kind=="fruit_bush"?"tropical_fruit":"berry",resourceId); return;
                case "mushroom": CreateForage(parent,x,z,kind,"mushroom",resourceId); return;
                case "glow_mushroom": CreateHarvestable(parent,x,z,kind,"glow_mushroom",1,1,new Color(.28f,.68f,.82f),random,resourceId); return;
                case "mushroom_purple": CreateHarvestable(parent,x,z,kind,"purple_mushroom",1,1,new Color(.48f,.18f,.58f),random,resourceId); return;
                case "toxic_shroom": CreateHarvestable(parent,x,z,kind,"toxic_mushroom",1,1,new Color(.62f,.12f,.18f),random,resourceId); return;
                case "ancient_pillar": case "ruin_statue": case "artifact_pile":
                    CreateDecoration(parent,x,z,kind,resourceId); return;
            }
        }

        private GameObject CreateLegacyVisual(string assetKey,Transform parent,Vector3 position,Vector3 scale,
            PrimitiveType fallbackShape,Color fallbackColor)
        {
            var prefab=Resources.Load<GameObject>("LegacyWorld/"+assetKey);
            GameObject visual;
            if(prefab!=null)
            {
                visual=Instantiate(prefab,parent);
                visual.transform.position=position;
                visual.transform.localScale=scale;
                var sprite=visual.GetComponent<SpriteRenderer>();
                if(sprite!=null)sprite.color=Color.white;
                if(visual.GetComponent<Collider>()==null)visual.AddComponent<BoxCollider>();
            }
            else
            {
                visual=GameObject.CreatePrimitive(fallbackShape);
                visual.transform.SetParent(parent,true);
                visual.transform.position=position;
                visual.transform.localScale=scale;
                ApplyColor(visual.GetComponent<Renderer>(),fallbackColor);
            }
            return visual;
        }

        private void CreateTree(Transform parent,float x,float z,string label,string sourceKind,string itemId,int amount,int hits,
            Color trunkColor,Color leafColor,System.Random random,string resourceId)
        {
            var height=Mathf.Lerp(2.4f,4.2f,(float)random.NextDouble());
            var surface=GetSurfaceHeight(x,z);
            var trunk=CreateLegacyVisual(sourceKind,parent,new Vector3(x,surface+height*.5f,z),
                new Vector3(2.1f,height,0.2f),PrimitiveType.Cylinder,trunkColor);
            trunk.name=label;
            ApplyColor(trunk.GetComponent<Renderer>(),trunkColor);
            var harvest=trunk.AddComponent<HarvestableNode>();
            harvest.itemId=itemId; harvest.yield=amount; harvest.hitsRequired=hits; harvest.displayName=label;
                        harvest.persistentId=resourceId; harvest.worldStreamer=this;
            LegacyNatureCatalog.ConfigureHarvestable(harvest,sourceKind,random);
            if (trunk.GetComponent<SpriteRenderer>() == null)
            {
                var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name=label+"_Canopy"; crown.transform.SetParent(trunk.transform,true);
                crown.transform.position=new Vector3(x,surface+height+.45f,z);
                crown.transform.localScale=new Vector3(2f,1.7f,2f);
                var crownCollider=crown.GetComponent<Collider>(); if(crownCollider!=null) Destroy(crownCollider);
                ApplyColor(crown.GetComponent<Renderer>(),leafColor);
            }
        }

        private void CreateRock(Transform parent,float x,float z,string label,string itemId,int amount,int hits,
            Color color,PrimitiveType shape,System.Random random,string resourceId)
        {
            var size=label=="boulder"?1.5f:Mathf.Lerp(.55f,1.2f,.5f);
            var rock=CreateLegacyVisual(label,parent,new Vector3(x,GetSurfaceHeight(x,z)+size*.34f,z),
                new Vector3(size*1.2f,size*.75f,size),shape,color);
            rock.name=label;
            ApplyColor(rock.GetComponent<Renderer>(),color);
            var harvest=rock.AddComponent<HarvestableNode>();
            harvest.itemId=itemId; harvest.yield=amount; harvest.hitsRequired=hits; harvest.displayName=label;
                        harvest.persistentId=resourceId; harvest.worldStreamer=this;
            LegacyNatureCatalog.ConfigureHarvestable(harvest,label,random);
        }

        private void CreateHarvestable(Transform parent,float x,float z,string label,string itemId,int amount,int hits,Color color,System.Random random,string resourceId)
        {
            var plant=CreateLegacyVisual(label,parent,new Vector3(x,GetSurfaceHeight(x,z)+.35f,z),
                new Vector3(.9f,.9f,.2f),PrimitiveType.Sphere,color);
            plant.name=label;
            ApplyColor(plant.GetComponent<Renderer>(),color);
            var harvest=plant.AddComponent<HarvestableNode>();
            harvest.itemId=itemId; harvest.yield=amount; harvest.hitsRequired=hits; harvest.displayName=label;
                        harvest.persistentId=resourceId; harvest.worldStreamer=this;
            LegacyNatureCatalog.ConfigureHarvestable(harvest,label,random);
        }

        private void CreateForage(Transform parent,float x,float z,string label,string itemId,string resourceId)
        {
            var color=itemId=="toxic_mushroom"?new Color(.62f,.12f,.18f):itemId=="glow_mushroom"?new Color(.28f,.68f,.82f):new Color(.25f,.43f,.19f);
            var bush=CreateLegacyVisual(label,parent,new Vector3(x,GetSurfaceHeight(x,z)+.48f,z),
                new Vector3(1.05f,.9f,.2f),PrimitiveType.Sphere,color);
            bush.name=label;
            ApplyColor(bush.GetComponent<Renderer>(),color);
            var food=bush.AddComponent<ConsumableNode>();
            food.displayName=label;
            food.nutrition=itemId=="mushroom"?14f:itemId=="toxic_mushroom"?4f:itemId=="winter_berry"?9f:itemId=="tropical_fruit"?12f:10f;
            food.hydration=itemId=="berry"?4f:itemId=="winter_berry"?3f:itemId=="tropical_fruit"?8f:0f;
            food.energyRestore=itemId=="glow_mushroom"?45f:0f; food.usesRemaining=1;
            food.persistentId=resourceId; food.worldStreamer=this; food.sourceKind=label; food.regrowSeconds=LegacyNatureCatalog.GetRegrowSeconds(label);
        }

        private void CreateDecoration(Transform parent,float x,float z,string label,string resourceId)
        {
            var primitive=label=="ancient_pillar"?PrimitiveType.Cylinder:PrimitiveType.Cube;
            var scale=label=="ancient_pillar"?new Vector3(.7f,1.6f,.2f):new Vector3(1.2f,1.2f,.2f);
            var obj=CreateLegacyVisual(label,parent,new Vector3(x,GetSurfaceHeight(x,z)+.8f,z),scale,primitive,new Color(.48f,.45f,.37f));
            obj.name=label;
            ApplyColor(obj.GetComponent<Renderer>(),new Color(.48f,.45f,.37f));
            var collider=obj.GetComponent<Collider>(); if(collider!=null) collider.isTrigger=true;
        }

        private void ApplyColor(Renderer renderer,Color color)
        {
            if(renderer==null)return;
            if(renderer is SpriteRenderer spriteRenderer){spriteRenderer.color=Color.white;return;}
            renderer.sharedMaterial=_terrainMaterial;
            renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor("_BaseColor",color);
            _propertyBlock.SetColor("_Color",color);
            renderer.SetPropertyBlock(_propertyBlock);
        }

        private float SampleHeight(float x, float z)
        {
            var seedX = (worldSeed & 0xffff) * 0.00137f;
            var seedZ = ((worldSeed >> 16) & 0xffff) * 0.00191f;
            var a = Mathf.PerlinNoise((x + seedX) * noiseScale, (z + seedZ) * noiseScale);
            var b = Mathf.PerlinNoise((x - seedZ) * noiseScale * 2.1f, (z + seedX) * noiseScale * 2.1f);
            return a * 5.5f + b * 1.2f - 3.0f;
        }

        private void OnDestroy()
        {
            foreach (var chunk in _loaded.Values)
            {
                if (chunk == null) continue;
                var filter = chunk.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null) Destroy(filter.sharedMesh);
                var renderer = chunk.GetComponent<MeshRenderer>();
                if (renderer != null && renderer.sharedMaterial != null && renderer.sharedMaterial != _terrainMaterial)
                    Destroy(renderer.sharedMaterial);
            }
            if (_terrainMaterial != null) Destroy(_terrainMaterial);
            if (_ownsRuntimeCatalog && _runtimeBiomeCatalog != null) Destroy(_runtimeBiomeCatalog);
        }
    }
}