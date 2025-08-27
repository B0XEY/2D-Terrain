using System.Collections.Generic;
using BoxeyUtils.Attributes;
using UnityEngine;
using Procedural.Utils;
using Random = UnityEngine.Random;

namespace Procedural {
    public class WorldManager : MonoBehaviour {
        private float _startTime;
        private void RandomSeed() => seed = Random.Range(-100000, 100000);
        private void ToggleRandom() => randomSeed = !randomSeed;
        [Header("Settings"), Line] 
        [SerializeField, InlineButton(nameof(RandomSeed), "R")] private int seed;
        [SerializeField] private bool randomSeed;
        [Space]
        [SerializeField] private int mapSize = 3;
        [SerializeField] private int chunkSize = 300;
        [SerializeField] private bool autoUpdate;
        [SerializeField, FoldableInspector, OnChanged(nameof(UpdateMap))] private WorldSettings worldSettings;

        private void UpdateMap() {
            if (autoUpdate && mapSize <= 3) CreateLandInstant();
        }

        [Header("World Objects"), Line] 
        [SerializeField] private GameObject[] ruinObjects;
        
        [Header("References/Debug"), Line] 
        [SerializeField] private Transform player;
        [SerializeField] private float maxDistance;
        [SerializeField] private GameObject chunkObject;
        [SerializeField] private bool drawGizmos;
        [SerializeField, ShowIf("drawGizmos")] private bool drawChunkBounds;
        [ShowOnly] public float _timeTaken;
        
        private Dictionary<Vector3, WorldChunk> _chunks;

        private void Update() {
            var IsComplete = _chunks != null && _chunks.Count >= (mapSize * mapSize);
            if (IsComplete) {
                foreach (var chunk in _chunks) {
                    var distance = Vector3.Distance(player.position, chunk.Key);
                    chunk.Value.SetChunkActive(distance < maxDistance);
                    chunk.Value.UpdateVisualObjects(distance < maxDistance);
                }
            }
        }


        [Button]
        private void CreateLandInstant() {
            _startTime = Time.realtimeSinceStartup;
            DestroyLand();
            if (randomSeed) RandomSeed();
            if (_chunks == null) _chunks = new Dictionary<Vector3, WorldChunk>();
            else _chunks.Clear();
            //Set randomness
            Random.InitState(seed);
            
            //Set Camera Color
            if (Camera.main != null) Camera.main.backgroundColor = worldSettings.WorldMaterial.GetColor("_GroundColor");
            //Create Map
            for (var x = 0; x < mapSize; x++) {
                for (var z = 0; z < mapSize; z++) {
                    CreateChunk(new Vector3Int( x * chunkSize, 0, z * chunkSize));
                }
            }
            _timeTaken = (Time.realtimeSinceStartup - _startTime);
        }
        [Button]
        private void DestroyLand() {
            //Clear Old Map
            _chunks?.Clear();
            var currentTry = 0;
            while (transform.childCount > 0 && currentTry <= mapSize) {
                foreach (Transform child in transform) {
                    if (Application.isPlaying) Destroy(child.gameObject);
                    else DestroyImmediate(child.gameObject);
                }
                currentTry++;
            }
        }

        private void CreateChunk(Vector3Int position) {
            var map = ProceduralUtils.CreateNoiseMap(seed, chunkSize, worldSettings.NoiseScale + 150, worldSettings.Octaves, worldSettings.Persistance, worldSettings.Lacunarity, worldSettings.Offset, position);
            var obj = Instantiate(chunkObject, transform);
            var offsetValue = (chunkSize * mapSize * 0.5f) - (chunkSize * 0.5f);
            var chunkPosition = new Vector3(position.x - offsetValue, position.y, -position.z + offsetValue);
            obj.transform.position = new Vector3(chunkPosition.x, chunkPosition.y, chunkPosition.z);
            obj.name = "Chunk: " + obj.transform.position;
            //Mesh
            var mesh = ProceduralUtils.GenerateMesh(map, worldSettings.HeightMultiplier + 7.5f, worldSettings.HeightCurve).CreateMesh();
            obj.TryGetComponent<MeshFilter>(out var meshFilter);
            meshFilter.sharedMesh = mesh;
            obj.TryGetComponent<MeshCollider>(out var meshCollider);
            meshCollider.sharedMesh = mesh;
            //Visuals
            obj.TryGetComponent<MeshRenderer>(out var meshRenderer);
            worldSettings.WorldMaterial.SetInt("_Seed", seed);
            meshRenderer.sharedMaterial = worldSettings.WorldMaterial;
            //Create Chunk Object
            var chunk = new WorldChunk(player, obj, chunkSize, worldSettings);
            var distance = Vector3.Distance(player.position, chunkPosition);
            _chunks.Add(chunkPosition, chunk);
            if (worldSettings.Resources.Length > 0) chunk.UpdateVisualObjects(distance < maxDistance);
            //Spawn Ruins
            
        }

        private void OnDrawGizmos() {
            if (!drawGizmos) return;
            var color = worldSettings.GameDifficulty switch {
                WorldSettings.Difficulty.easy => new Color(49 / 255f, 255 / 255f, 175 / 255f),
                WorldSettings.Difficulty.normal => new Color(91 / 255f, 255 / 255f, 42 / 255f),
                WorldSettings.Difficulty.hard => new Color(250 / 255f, 255 / 255f, 37 / 255f),
                WorldSettings.Difficulty.extreme => new Color(255 / 255f, 122 / 255f, 32 / 255f),
                WorldSettings.Difficulty.death => new Color(255 / 255f, 45 / 255f, 58 / 255f),
                _ => Color.white
            };
            Gizmos.color = color;
            Gizmos.DrawCube(transform.position, new Vector3(chunkSize * mapSize, 0, chunkSize * mapSize));
            if (drawChunkBounds && _chunks != null) { 
                foreach (var chunk in _chunks) {
                    Gizmos.color = Color.gray;
                    Gizmos.DrawWireCube(new Vector3(chunk.Key.x, chunk.Key.y + 15, chunk.Key.z), new Vector3(chunkSize, 0, chunkSize));
                }
            }
        }
    }
}