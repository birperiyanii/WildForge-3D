using System.Collections.Generic;
using UnityEngine;
using WildForge.Survival;
using WildForge.World;

namespace WildForge.Ecology
{
    public sealed class WildlifeSystem : MonoBehaviour
    {
        private enum Species { Rabbit, Deer, Fox, Wolf }

        private sealed class Animal
        {
            public Transform root;
            public Species species;
            public Vector3 destination;
            public float nextDecision;
            public float nextAttack;
            public float health;
        }

        [Header("References")]
        public Transform player;
        public SurvivalVitals playerVitals;
        public WorldStreamer world;
        [Header("Population")]
        [Range(0, 40)] public int rabbits = 16;
        [Range(0, 24)] public int deer = 9;
        [Range(0, 16)] public int foxes = 5;
        [Range(0, 12)] public int wolves = 4;
        [Min(8f)] public float spawnRadius = 34f;
        [Min(5f)] public float despawnRadius = 62f;

        private readonly List<Animal> animals = new();
        private Material animalMaterial;

        private void Start()
        {
            if (player == null)
            {
                var playerObject = GameObject.FindWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }
            if (player != null && playerVitals == null) playerVitals = player.GetComponent<SurvivalVitals>();
            if (world == null) world = FindFirstObjectByType<WorldStreamer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            animalMaterial = new Material(shader) { name = "Wildlife Low Poly Material" };
            SpawnPopulation(Species.Rabbit, rabbits);
            SpawnPopulation(Species.Deer, deer);
            SpawnPopulation(Species.Fox, foxes);
            SpawnPopulation(Species.Wolf, wolves);
        }

        private void SpawnPopulation(Species species, int count)
        {
            if (player == null) return;
            var random = new System.Random(unchecked((world != null ? world.worldSeed : 1) * 397 + (int)species * 7919));
            for (var i = 0; i < count; i++)
            {
                var angle = (float)random.NextDouble() * Mathf.PI * 2f;
                var distance = Mathf.Lerp(spawnRadius * .45f, spawnRadius, (float)random.NextDouble());
                var position = player.position + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                if (world != null) position.y = world.GetSurfaceHeight(position.x, position.z);
                var root = new GameObject(species.ToString());
                root.transform.position = position;
                BuildModel(root.transform, species);
                var collider = root.AddComponent<CapsuleCollider>();
                collider.height = species == Species.Deer ? 1.45f : .8f;
                collider.radius = species == Species.Deer ? .34f : .24f;
                collider.center = Vector3.up * collider.height * .5f;
                animals.Add(new Animal { root = root.transform, species = species, health = species == Species.Wolf ? 22f : species == Species.Deer ? 12f : species == Species.Fox ? 8f : 4f, destination = position });
            }
        }

        private void Update()
        {
            if (player == null) return;
            var dt = Time.deltaTime;
            for (var i = animals.Count - 1; i >= 0; i--)
            {
                var animal = animals[i];
                if (animal.root == null) { animals.RemoveAt(i); continue; }
                var position = animal.root.position;
                var flatPlayer = player.position; flatPlayer.y = position.y;
                var distance = Vector3.Distance(position, flatPlayer);
                if (distance > despawnRadius)
                {
                    Destroy(animal.root.gameObject);
                    animals.RemoveAt(i);
                    continue;
                }

                var speed = animal.species == Species.Deer ? 3.2f : animal.species == Species.Wolf ? 2.8f : animal.species == Species.Fox ? 2.5f : 1.8f;
                var fleeRange = animal.species == Species.Deer ? 12f : animal.species == Species.Rabbit ? 9f : 0f;
                var isPredator = animal.species == Species.Wolf;
                if (isPredator && distance < 11f)
                {
                    animal.destination = flatPlayer;
                    if (distance < 1.65f && Time.time >= animal.nextAttack && playerVitals != null)
                    {
                        playerVitals.ApplyDamage(9f);
                        animal.nextAttack = Time.time + 1.3f;
                    }
                }
                else if (fleeRange > 0f && distance < fleeRange)
                {
                    var away = (position - flatPlayer).normalized;
                    animal.destination = position + away * 10f;
                }
                else if (Time.time >= animal.nextDecision || Vector3.Distance(position, animal.destination) < 1.2f)
                {
                    var angle = Random.value * Mathf.PI * 2f;
                    var radius = Random.Range(3f, 9f);
                    animal.destination = position + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                    animal.nextDecision = Time.time + Random.Range(2f, 5f);
                }

                var destination = animal.destination;
                destination.y = position.y;
                var direction = destination - position;
                if (direction.sqrMagnitude > .2f)
                {
                    var step = direction.normalized * speed * dt;
                    animal.root.position += step;
                    animal.root.rotation = Quaternion.Slerp(animal.root.rotation, Quaternion.LookRotation(direction), dt * 5f);
                }
                if (world != null)
                {
                    var p = animal.root.position;
                    p.y = world.GetSurfaceHeight(p.x, p.z);
                    animal.root.position = p;
                }
            }
        }

        private void BuildModel(Transform root, Species species)
        {
            var body = species == Species.Rabbit ? new Color(.62f,.54f,.43f) :
                       species == Species.Deer ? new Color(.48f,.29f,.15f) :
                       species == Species.Fox ? new Color(.78f,.29f,.10f) : new Color(.30f,.31f,.34f);
            var cream = new Color(.86f,.79f,.66f);
            var bodyLength = species == Species.Deer ? .95f : .62f;
            var bodyHeight = species == Species.Deer ? .52f : .34f;
            Part(root, PrimitiveType.Sphere, new Vector3(0, bodyHeight, 0), new Vector3(bodyLength, bodyHeight, bodyLength*.62f), body);
            Part(root, PrimitiveType.Sphere, new Vector3(0, bodyHeight*.95f, bodyLength*.47f), Vector3.one * (species == Species.Deer ? .32f : .25f), body);
            Part(root, PrimitiveType.Sphere, new Vector3(0, bodyHeight*.78f, bodyLength*.60f), new Vector3(.17f,.12f,.13f), cream);
            var legCount = species == Species.Rabbit ? 2 : 4;
            for (var i = 0; i < legCount; i++)
            {
                var x = legCount == 2 ? (i == 0 ? -.16f : .16f) : (i < 2 ? -.22f : .22f);
                var z = legCount == 2 ? -.08f : (i % 2 == 0 ? -.22f : .22f);
                Part(root, PrimitiveType.Capsule, new Vector3(x,.17f,z), new Vector3(.10f,.32f,.10f), body*.82f);
            }
            if (species == Species.Rabbit)
            {
                Part(root, PrimitiveType.Capsule, new Vector3(-.09f,.64f,.28f), new Vector3(.09f,.38f,.08f), body);
                Part(root, PrimitiveType.Capsule, new Vector3(.09f,.64f,.28f), new Vector3(.09f,.38f,.08f), body);
            }
            if (species == Species.Deer)
            {
                Part(root, PrimitiveType.Cylinder, new Vector3(-.13f,.83f,.44f), new Vector3(.035f,.35f,.035f), cream, 25f);
                Part(root, PrimitiveType.Cylinder, new Vector3(.13f,.83f,.44f), new Vector3(.035f,.35f,.035f), cream, -25f);
            }
            if (species == Species.Fox || species == Species.Wolf)
                Part(root, PrimitiveType.Capsule, new Vector3(0,.28f,-.53f), new Vector3(.28f,.30f,.52f), body);
        }

        private void Part(Transform root, PrimitiveType shape, Vector3 position, Vector3 scale, Color color, float tilt = 0f)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = "AnimalMesh";
            part.transform.SetParent(root, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
            var childCollider = part.GetComponent<Collider>();
            if (childCollider != null) Destroy(childCollider);
            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = animalMaterial;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", color);
            block.SetColor("_Color", color);
            renderer.SetPropertyBlock(block);
        }

        private void OnDestroy()
        {
            if (animalMaterial != null) Destroy(animalMaterial);
        }
    }
}
