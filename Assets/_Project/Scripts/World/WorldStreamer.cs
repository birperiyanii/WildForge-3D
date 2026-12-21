using System.Collections.Generic;
using WildForge.Interaction;
using UnityEngine;

namespace WildForge.World
{
    public sealed class WorldStreamer : MonoBehaviour
    {
        [Header("Streaming")]
        [Min(8)] public int chunkSize = 24;
        [Range(8, 64)] public int resolution = 24;
        [Range(1, 6)] public int viewRadius = 2;
        [Min(0.001f)] public float noiseScale = 0.035f;
        public int worldSeed = 20261221;
        public Transform target;

        [Header("Biomes")]
        public BiomeCatalog biomeCatalog;
        [Min(16f)] public float biomeRegionSize = 96f;
        [Min(0.0001f)] public float climateNoiseScale = 0.0014f;

        private readonly Dictionary<Vector2Int, GameObject> _loaded = new();
        private readonly Dictionary<Vector2Int, BiomeDefinition> _biomeCache = new();
        private readonly HashSet<string> _depletedResourceIds = new();
        private Material _terrainMaterial;
        private BiomeCatalog _runtimeBiomeCatalog;
        private MaterialPropertyBlock _propertyBlock;
        private bool _ownsRuntimeCatalog;
        private Vector2Int _lastCenter = new(int.MinValue, int.MinValue);

        private void Awake()
        {
            var shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            _terrainMaterial = new Material(shader) { name = "Runtime Terrain Material", color = Color.white };
            _propertyBlock = new MaterialPropertyBlock();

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
            if (target != null && WorldToChunk(target.position) != _lastCenter) RefreshChunks(false);
        }

        public float GetSurfaceHeight(float worldX, float worldZ)
        {
            var height = SampleHeight(worldX, worldZ);
            var biome = GetBiomeAt(worldX, worldZ);
            if (biome != null && biome.Id == SurfaceBiomeId.Mountains)
                height += Mathf.PerlinNoise(worldX * noiseScale * 1.8f, worldZ * noiseScale * 1.8f) * 2.4f;
            return height;
        }

        public bool IsResourceDepleted(string resourceId) => !string.IsNullOrEmpty(resourceId) && _depletedResourceIds.Contains(resourceId);

        public void MarkResourceDepleted(string resourceId)
        {
            if (!string.IsNullOrEmpty(resourceId)) _depletedResourceIds.Add(resourceId);
        }

        public List<string> CaptureDepletedResources() => new List<string>(_depletedResourceIds);

        public void RestoreDepletedResources(List<string> resourceIds)
        {
            _depletedResourceIds.Clear();
            if (resourceIds == null) return;
            foreach (var id in resourceIds)
                if (!string.IsNullOrWhiteSpace(id)) _depletedResourceIds.Add(id);
        }

        public BiomeDefinition GetBiomeAt(float worldX, float worldZ)
        {
            if (biomeCatalog == null) return null;
            var regionX = Mathf.FloorToInt(worldX / biomeRegionSize);
            var regionZ = Mathf.FloorToInt(worldZ / biomeRegionSize);
            var key = new Vector2Int(regionX, regionZ);
            if (_biomeCache.TryGetValue(key, out var cached)) return cached;

            var sampleX = (regionX + 0.5f) * biomeRegionSize;
            var sampleZ = (regionZ + 0.5f) * biomeRegionSize;
            var seedA = (worldSeed & 0xffff) * 0.00113f;
            var seedB = ((worldSeed >> 16) & 0xffff) * 0.00171f;
            var temperature = Mathf.PerlinNoise((sampleX + seedA) * climateNoiseScale, (sampleZ - seedB) * climateNoiseScale);
            var moisture = Mathf.PerlinNoise((sampleX - seedB + 1731f) * climateNoiseScale, (sampleZ + seedA - 927f) * climateNoiseScale);
            var elevation = SampleHeight(sampleX, sampleZ);
            var biome = biomeCatalog.Select(temperature, moisture, elevation, worldSeed, regionX, regionZ);

            if (biome == null && biomeCatalog.SurfaceBiomes.Count > 0)
                biome = biomeCatalog.SurfaceBiomes[0];

            _biomeCache.Add(key, biome);
            return biome;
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
                color = biome != null ? biome.MapColor : new Color(0.34f, 0.48f, 0.27f)
            };
            renderer.sharedMaterial = chunkMaterial;
            var mesh = BuildMesh(coordinate);
            filter.sharedMesh = mesh;
            collider.sharedMesh = mesh;
            SpawnBiomeResources(coordinate, chunk, biome);
            _loaded.Add(coordinate, chunk);
        }

        private Mesh BuildMesh(Vector2Int coordinate)
        {
            var side = resolution + 1;
            var vertices = new Vector3[side * side];
            var uvs = new Vector2[vertices.Length];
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


        private void SpawnBiomeResources(Vector2Int coordinate, GameObject chunk, BiomeDefinition biome)
        {
            if (biome == null) return;
            var seed = unchecked(worldSeed * 486187739 ^ coordinate.x * 16777619 ^ coordinate.y * 374761393);
            var random = new System.Random(seed);
            int treeCount = 0, rockCount = 0, bushCount = 0, waterCount = 0;
            string treeName = "Tree";
            Color trunkColor = new Color(0.30f, 0.19f, 0.10f);
            Color leafColor = new Color(0.18f, 0.42f, 0.16f);
            switch (biome.Id)
            {
                case SurfaceBiomeId.Forest: treeCount=5; rockCount=2; bushCount=3; break;
                case SurfaceBiomeId.DenseForest: treeCount=9; rockCount=2; bushCount=5; break;
                case SurfaceBiomeId.PineForest: treeCount=7; rockCount=3; treeName="Pine Tree"; leafColor=new Color(0.10f,0.28f,0.20f); break;
                case SurfaceBiomeId.BirchForest: treeCount=6; rockCount=2; bushCount=2; treeName="Birch Tree"; trunkColor=new Color(0.78f,0.75f,0.62f); leafColor=new Color(0.52f,0.66f,0.28f); break;
                case SurfaceBiomeId.OakForest: treeCount=6; rockCount=2; bushCount=3; treeName="Oak Tree"; break;
                case SurfaceBiomeId.Meadow: treeCount=1; rockCount=2; bushCount=5; break;
                case SurfaceBiomeId.Plains: treeCount=1; rockCount=3; bushCount=2; break;
                case SurfaceBiomeId.Savanna: treeCount=2; rockCount=3; bushCount=1; treeName="Acacia Tree"; leafColor=new Color(0.53f,0.48f,0.20f); break;
                case SurfaceBiomeId.Desert: rockCount=5; bushCount=1; break;
                case SurfaceBiomeId.Tundra: treeCount=1; rockCount=4; treeName="Hardy Pine"; leafColor=new Color(0.29f,0.39f,0.35f); break;
                case SurfaceBiomeId.Snowfield: treeCount=1; rockCount=3; treeName="Snow Pine"; leafColor=new Color(0.55f,0.68f,0.67f); break;
                case SurfaceBiomeId.Mountains: treeCount=1; rockCount=7; treeName="Mountain Pine"; break;
                case SurfaceBiomeId.Swamp: treeCount=5; rockCount=1; bushCount=4; waterCount=2; treeName="Swamp Tree"; trunkColor=new Color(0.20f,0.22f,0.13f); leafColor=new Color(0.24f,0.34f,0.17f); break;
                case SurfaceBiomeId.Jungle: treeCount=8; rockCount=2; bushCount=5; waterCount=1; treeName="Jungle Tree"; leafColor=new Color(0.08f,0.35f,0.13f); break;
                case SurfaceBiomeId.BambooForest: treeCount=9; rockCount=1; treeName="Bamboo"; trunkColor=new Color(0.35f,0.52f,0.18f); leafColor=new Color(0.25f,0.48f,0.15f); break;
                case SurfaceBiomeId.AutumnForest: treeCount=6; rockCount=2; bushCount=2; treeName="Autumn Tree"; leafColor=new Color(0.72f,0.30f,0.08f); break;
                case SurfaceBiomeId.FlowerFields: treeCount=1; rockCount=1; bushCount=7; break;
                case SurfaceBiomeId.VolcanicWastes: treeCount=1; rockCount=7; treeName="Ash Tree"; trunkColor=new Color(0.20f,0.18f,0.17f); leafColor=new Color(0.28f,0.20f,0.16f); break;
                case SurfaceBiomeId.CrystalGrove: treeCount=2; rockCount=5; bushCount=2; treeName="Crystal Tree"; trunkColor=new Color(0.25f,0.49f,0.58f); leafColor=new Color(0.35f,0.72f,0.80f); break;
                case SurfaceBiomeId.MushroomWoods: treeCount=4; rockCount=2; bushCount=5; treeName="Mushroom Tree"; leafColor=new Color(0.55f,0.30f,0.43f); break;
                case SurfaceBiomeId.AncientRuins: treeCount=2; rockCount=5; bushCount=2; treeName="Ancient Tree"; break;
                case SurfaceBiomeId.Ashlands: treeCount=1; rockCount=6; treeName="Burnt Tree"; trunkColor=new Color(0.18f,0.16f,0.15f); leafColor=new Color(0.25f,0.22f,0.19f); break;
                case SurfaceBiomeId.FrozenWastes: treeCount=1; rockCount=5; treeName="Frozen Pine"; leafColor=new Color(0.42f,0.57f,0.62f); break;
                case SurfaceBiomeId.Oasis: treeCount=4; bushCount=4; waterCount=3; treeName="Palm Tree"; trunkColor=new Color(0.48f,0.34f,0.17f); leafColor=new Color(0.18f,0.43f,0.20f); break;
            }
            var min=1.5f; var max=Mathf.Max(min+0.1f,chunkSize-1.5f);
            for(var i=0;i<treeCount;i++)
            {
                var x=coordinate.x*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                var z=coordinate.y*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                CreateTree(chunk.transform,x,z,treeName,trunkColor,leafColor,random,ResourceId(coordinate,"tree",i));
            }
            for(var i=0;i<rockCount;i++)
            {
                var x=coordinate.x*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                var z=coordinate.y*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                CreateRock(chunk.transform,x,z,random,biome.Id,ResourceId(coordinate,"rock",i));
            }
            for(var i=0;i<bushCount;i++)
            {
                var x=coordinate.x*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                var z=coordinate.y*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                CreateForage(chunk.transform,x,z,biome.Id,ResourceId(coordinate,"forage",i));
            }
            for(var i=0;i<waterCount;i++)
            {
                var x=coordinate.x*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                var z=coordinate.y*chunkSize+Mathf.Lerp(min,max,(float)random.NextDouble());
                CreateWaterSource(chunk.transform,x,z,ResourceId(coordinate,"water",i));
            }
        }

        private string ResourceId(Vector2Int coordinate,string kind,int index) => $"{worldSeed}:{coordinate.x}:{coordinate.y}:{kind}:{index}";

        private void CreateTree(Transform parent,float x,float z,string label,Color trunkColor,Color leafColor,System.Random random,string resourceId)
        {
            if (IsResourceDepleted(resourceId)) return;
            var height=Mathf.Lerp(2.4f,4.2f,(float)random.NextDouble());
            var surface=GetSurfaceHeight(x,z);
            var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name=label; trunk.transform.SetParent(parent,true);
            trunk.transform.position=new Vector3(x,surface+height*0.5f,z);
            trunk.transform.localScale=new Vector3(0.42f,height*0.5f,0.42f);
            ApplyColor(trunk.GetComponent<Renderer>(),trunkColor);
            var harvest=trunk.AddComponent<HarvestableNode>();
            harvest.itemId="wood"; harvest.yield=label=="Bamboo"?2:4; harvest.hitsRequired=4; harvest.displayName=label;
            harvest.persistentId=resourceId; harvest.worldStreamer=this;
            var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name=label+"_Canopy"; crown.transform.SetParent(parent,true);
            crown.transform.position=new Vector3(x,surface+height+0.45f,z);
            crown.transform.localScale=new Vector3(2f,1.7f,2f);
            var crownCollider=crown.GetComponent<Collider>(); if(crownCollider!=null) Destroy(crownCollider);
            ApplyColor(crown.GetComponent<Renderer>(),leafColor);
        }

        private void CreateRock(Transform parent,float x,float z,System.Random random,SurfaceBiomeId biomeId,string resourceId)
        {
            if (IsResourceDepleted(resourceId)) return;
            var size=Mathf.Lerp(0.55f,1.35f,(float)random.NextDouble());
            var surface=GetSurfaceHeight(x,z);
            var itemId="stone"; var label="Stone Deposit"; var color=new Color(0.43f,0.44f,0.46f);
            var shape=PrimitiveType.Sphere;
            switch(biomeId)
            {
                case SurfaceBiomeId.CrystalGrove: itemId="crystal"; label="Crystal Cluster"; color=new Color(0.28f,0.78f,0.91f); shape=PrimitiveType.Cube; break;
                case SurfaceBiomeId.VolcanicWastes:
                case SurfaceBiomeId.Ashlands: itemId="obsidian"; label="Obsidian Deposit"; color=new Color(0.16f,0.13f,0.15f); break;
                case SurfaceBiomeId.FrozenWastes:
                case SurfaceBiomeId.Snowfield: itemId="ice"; label="Ice Deposit"; color=new Color(0.55f,0.78f,0.88f); shape=PrimitiveType.Cube; break;
                case SurfaceBiomeId.AncientRuins: itemId="ancient_stone"; label="Ancient Stone"; color=new Color(0.57f,0.52f,0.42f); break;
                case SurfaceBiomeId.Desert: itemId="sandstone"; label="Sandstone"; color=new Color(0.72f,0.57f,0.34f); break;
            }
            var rock=GameObject.CreatePrimitive(shape);
            rock.name=label; rock.transform.SetParent(parent,true);
            rock.transform.position=new Vector3(x,surface+size*0.34f,z);
            rock.transform.localScale=new Vector3(size*1.2f,size*0.75f,size);
            if(shape==PrimitiveType.Cube) rock.transform.rotation=Quaternion.Euler(12f,31f,8f);
            ApplyColor(rock.GetComponent<Renderer>(),color);
            var harvest=rock.AddComponent<HarvestableNode>();
            harvest.itemId=itemId; harvest.yield=3; harvest.hitsRequired=3; harvest.displayName=label;
            harvest.persistentId=resourceId; harvest.worldStreamer=this;
        }

        private void CreateForage(Transform parent,float x,float z,SurfaceBiomeId biomeId,string resourceId)
        {
            if (IsResourceDepleted(resourceId)) return;
            var mushroom=biomeId==SurfaceBiomeId.MushroomWoods;
            var bush=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name=mushroom?"Mushroom Cluster":"Berry Bush"; bush.transform.SetParent(parent,true);
            bush.transform.position=new Vector3(x,GetSurfaceHeight(x,z)+0.48f,z);
            bush.transform.localScale=new Vector3(1.05f,0.75f,1.05f);
            ApplyColor(bush.GetComponent<Renderer>(),mushroom?new Color(0.62f,0.28f,0.47f):new Color(0.25f,0.43f,0.19f));
            var food=bush.AddComponent<ConsumableNode>();
            food.displayName=bush.name; food.nutrition=mushroom?8f:12f; food.hydration=2f; food.usesRemaining=3;
            food.persistentId=resourceId; food.worldStreamer=this;
        }


        private void CreateWaterSource(Transform parent,float x,float z,string resourceId)
        {
            if(IsResourceDepleted(resourceId)) return;
            var water=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name="Fresh Water"; water.transform.SetParent(parent,true);
            water.transform.position=new Vector3(x,GetSurfaceHeight(x,z)+0.08f,z);
            water.transform.localScale=new Vector3(1.7f,0.06f,1.7f);
            ApplyColor(water.GetComponent<Renderer>(),new Color(0.12f,0.48f,0.72f,0.82f));
            var source=water.AddComponent<ConsumableNode>();
            source.displayName="Fresh Water"; source.hydration=22f; source.usesRemaining=6;
            source.persistentId=resourceId; source.worldStreamer=this;
        }

        private void ApplyColor(Renderer renderer,Color color)
        {
            if(renderer==null)return;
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