using System.Collections.Generic;
using UnityEngine;

namespace WildForge.World
{
    public sealed class WorldStreamer : MonoBehaviour
    {
        [Min(8)] public int chunkSize = 24;
        [Range(8, 64)] public int resolution = 24;
        [Range(1, 6)] public int viewRadius = 2;
        [Min(0.001f)] public float noiseScale = 0.035f;
        public int worldSeed = 20261221;
        public Transform target;
        private readonly Dictionary<Vector2Int, GameObject> _loaded = new();
        private Material _terrainMaterial;
        private Vector2Int _lastCenter = new(int.MinValue, int.MinValue);

        private void Awake()
        {
            var shader = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null
                ? Shader.Find("Standard")
                : Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            _terrainMaterial = new Material(shader) { name = "Runtime Terrain Material", color = new Color(0.34f, 0.48f, 0.27f) };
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

        public float GetSurfaceHeight(float worldX, float worldZ) => SampleHeight(worldX, worldZ);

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
            renderer.sharedMaterial = _terrainMaterial;
            var mesh = BuildMesh(coordinate);
            filter.sharedMesh = mesh;
            collider.sharedMesh = mesh;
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
                var height = SampleHeight(worldX, worldZ);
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
                var left = SampleHeight(worldX - sampleStep, worldZ);
                var right = SampleHeight(worldX + sampleStep, worldZ);
                var down = SampleHeight(worldX, worldZ - sampleStep);
                var up = SampleHeight(worldX, worldZ + sampleStep);
                normals[index] = new Vector3(left - right, sampleStep * 2f, down - up).normalized;
            }
            mesh.normals = normals;
            mesh.RecalculateBounds();
            return mesh;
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
            if (_terrainMaterial != null) Destroy(_terrainMaterial);
        }
    }
}