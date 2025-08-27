using BoxeyUtils;
using Game.Resources;
using Procedural.Utils;
using UnityEngine;

namespace Procedural {
    public class WorldChunk {
        private static readonly int steepnessValue = Shader.PropertyToID("_SteepnessValue");
        private bool _resourcesSpawned;
        
        private readonly GameObject _resourceHolder;
        private readonly Transform _player;
        private readonly GameObject _chunkObj;
        private readonly float _chunkSize;
        private readonly WorldSettings _settings;

        public WorldChunk(Transform player, GameObject chunkObj, float chunkSize, WorldSettings settings) {
            _player = player;
            _chunkObj = chunkObj;
            _chunkSize = chunkSize;
            _settings = settings;

            _resourceHolder = _chunkObj.transform.GetChild(0).gameObject;
            _resourcesSpawned = false;
        }
        
        public void SetChunkActive(bool value) {
            if (_chunkObj.activeSelf != value) _chunkObj.SetActive(value);
        }

        public void UpdateVisualObjects(bool makeVisible) {
            if (makeVisible && !_resourcesSpawned) {
                PopulateChunkResources();
                //PopulateChunkFoliage();
                _resourcesSpawned = true;
            }else {
                var value = makeVisible && _resourcesSpawned;
                if (_resourceHolder.activeSelf != value) _resourceHolder.SetActive(value);
            }
        }
        
        private void PopulateChunkResources() {
            var viewBox = _player.GetChild(0).gameObject;
            for (var i = 0; i < _settings.MaxResourceNodes / 0.5f; i++) {
                var percent = Random.Range(0f, 1f);
                if (percent <= _settings.ResourceNodeSpawnChance) {
                    //Create Node
                    var nodePrefab = _settings.Resources.Random();
                    var halfSize = _chunkSize / 2f;
                    var value = _settings.WorldMaterial.GetFloat(WorldChunk.steepnessValue);
                    for (var trys = 0; trys < 5; trys++) { //5 is the max trys for spawning the object
                        var nodeStartPosition = _chunkObj.transform.position + new Vector3(Random.Range(-halfSize, halfSize), 100, Random.Range(-halfSize, halfSize));
                        var ray = new Ray(nodeStartPosition, Vector3.down);
                        if (!Physics.Raycast(ray, out var hit)) continue;
                        //Hit Land
                        var steepness = Vector3.Dot(hit.normal, Vector3.up);
                        if (steepness >= value) {
                            //Create The Object
                            var range = new Vector2(-180, 180f);
                            var rotation = new Vector3(range.Random(), range.Random(), range.Random());
                            var spawnedObject  = Object.Instantiate(nodePrefab, hit.point, Quaternion.Euler(rotation), _resourceHolder.transform);
                            spawnedObject.TryGetComponent<ResourceNode>(out var node);
                            node.Init(viewBox);
                            break;
                        }
                    }
                }
            }
        }
        private void PopulateChunkFoliage() {
            var viewBox = _player.GetChild(0).gameObject;
            for (var i = 0; i < _settings.FoliageAmount / 0.5f; i++) {
                var foliageObject = _settings.FoliageObjects.Random();
                var halfSize = _chunkSize / 2f;
                var value = _settings.WorldMaterial.GetFloat(WorldChunk.steepnessValue);
                for (var trys = 0; trys < 5; trys++) { //5 is the max trys for spawning the object
                    var foliageStartPosition = _chunkObj.transform.position + new Vector3(Random.Range(-halfSize, halfSize), 100, Random.Range(-halfSize, halfSize));
                    var ray = new Ray(foliageStartPosition, Vector3.down);
                    if (!Physics.Raycast(ray, out var hit)) continue;
                    //Hit Land
                    var steepness = Vector3.Dot(hit.normal, Vector3.up);
                    if (steepness >= value) {
                        //Create The Object
                        var rotation = Quaternion.Euler(hit.normal);
                        var spawnedObject  = Object.Instantiate(foliageObject, hit.point, rotation, _resourceHolder.transform);
                        spawnedObject.TryGetComponent<ResourceNode>(out var node);
                        node.Init(viewBox);
                        break;
                    }
                }
            }
        }

        
    }
}