using UnityEngine;
using Random = System.Random;

namespace Procedural.Utils {
    public static class ProceduralUtils {
        public static float[,] CreateNoiseMap(int seed, int mapSize, float scale, int octaves, float persistance, float lacunarity, Vector2 offset, Vector3 chunkOffset) {
            mapSize += 2;
            var map = new float[(mapSize + 1), (mapSize + 1)];
            var prng = new Random(seed);
            var maxValue = 0f;
            var amplitude = 1f;
            
            
            var octaveOffsets = new Vector2[octaves];
            for (var i = 0; i < octaves; i++) {
                var x = prng.Next(-10000, 10000) + offset.x;
                var y = prng.Next(-10000, 10000) + offset.y;
                octaveOffsets[i] = new Vector2(x, y);
                maxValue += amplitude;
                amplitude *= persistance;
            }
            
            if (scale <= 0) scale = 0.001f;
            //NativeArray<float> noiseMap = new NativeArray<float>((mapSize + 1) * (mapSize + 1), Allocator.TempJob);
            //NativeArray<float> noiseMap = new NativeArray<float>((mapSize + 1) * (mapSize + 1), Allocator.TempJob);

            var halfSize = mapSize / 2f;
            for (var x = 0; x <= mapSize; x++) {
                for (var y = 0; y <= mapSize; y++) {
                    amplitude = 1f;
                    var frequency = 1f;
                    var heightValue = 0f;
                    
                    for (var i = 0; i < octaves; i++) {
                        var sampleX = ((x + chunkOffset.x - halfSize) / scale) * frequency + octaveOffsets[i].x;
                        var sampleY = ((y + chunkOffset.z - halfSize) / scale) * frequency + octaveOffsets[i].y;
                        heightValue += (Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1) * amplitude;

                        amplitude *= persistance;
                        frequency *= lacunarity;
                    }
                    map[x, y] = heightValue;
                }
            }

            var index = 0;
            for (var x = 0; x <= mapSize; x++) {
                for (var y = 0; y <= mapSize; y++) {
                    var normalizedHeight = (map[x, y] + 1) / (2f * maxValue / 1.7f);
                    map[x, y] = normalizedHeight;
                    index++;
                }
            }
            return map;
        }
        public static ChunkMeshData GenerateMesh(float[,] noiseMap, float heightMultiplier, AnimationCurve heightCurve) {
            var borderedSize = noiseMap.GetLength(0);
            var meshSize = borderedSize - 2;
            var halfX = (meshSize - 1) / -2f;
            var halfZ = (meshSize - 1) / 2f;

            var data = new ChunkMeshData(borderedSize);
            var vertexIndices = new int[borderedSize][];
            for (int index = 0; index < borderedSize; index++) {
                vertexIndices[index] = new int[borderedSize];
            }

            var meshVertexIndex = 0;
            var boarderVertexIndex = -1;
            
            for (var x = 0; x < borderedSize; x++) {
                for (var y = 0; y < borderedSize; y++) {
                    var isEdge = (x == 0) || (x == borderedSize - 1) || (y == 0) || (y == borderedSize - 1);
                    if (isEdge) {
                        vertexIndices[x][y] = boarderVertexIndex;
                        boarderVertexIndex--;
                    }else {
                        vertexIndices[x][y] = meshVertexIndex;
                        meshVertexIndex++;
                    }
                }
            }
            
            for (var x = 0; x < borderedSize; x++) {
                for (var y = 0; y < borderedSize; y++) {
                    var vertexIndex = vertexIndices[x][y];
                    var percent = new Vector2((x - 1) / (float)meshSize, (y - 1) / (float)meshSize);
                    var height = heightCurve.Evaluate(noiseMap[x, y]) * heightMultiplier;
                    var vertPosition = new Vector3(halfX + percent.x * meshSize, height, halfZ - percent.y * meshSize);
                    data.AddVertex(vertPosition, percent, vertexIndex);
                    
                    if (x < (borderedSize - 1) && y < (borderedSize - 1)) {
                        var a = vertexIndices[x][y];
                        var b = vertexIndices[x + 1][y];
                        var c = vertexIndices[x][y + 1];
                        var d = vertexIndices[x + 1][y + 1];
                        data.AddTriangle(a, d, c);
                        data.AddTriangle(d, a, b);
                    }
                }
            }

            return data;
        }
    }

    public class ChunkMeshData {
        private readonly Vector3[] _borderVertices;
        private readonly int[] _borderTriangles;
        private int _borderTriangleIndex;
        
        private readonly Vector3[] _meshVertices;
        private readonly Vector2[] _uvs;
        private readonly int[] _meshTriangles;
        private int _meshTriangleIndex;

        public ChunkMeshData(int size) {
            _meshVertices = new Vector3[size * size];
            _uvs = new Vector2[size * size];
            _meshTriangles = new int[(size-1) * (size-1) * 6];

            _borderVertices = new Vector3[size * 4 + 4];
            _borderTriangles = new int[24 * size];
        }
        public void AddVertex(Vector3 vertexPosition, Vector2 uv, int vertexIndex) {
            if (vertexIndex < 0) {
                _borderVertices[-vertexIndex - 1] = vertexPosition;
            }else {
                _meshVertices[vertexIndex] = vertexPosition;
                _uvs[vertexIndex] = uv;
            }
        }
        public void AddTriangle(int a, int b, int c) {
            if (a < 0 || b < 0 || c < 0) {
                _borderTriangles[_borderTriangleIndex] = a;
                _borderTriangles[_borderTriangleIndex + 1] = b;
                _borderTriangles[_borderTriangleIndex + 2] = c;
                _borderTriangleIndex += 3;
            }else {
                _meshTriangles[_meshTriangleIndex] = a;
                _meshTriangles[_meshTriangleIndex + 1] = b;
                _meshTriangles[_meshTriangleIndex + 2] = c;
                _meshTriangleIndex += 3;
            }
        }
        private Vector3[] CalculateNormals() {
            var vertexNormals = new Vector3[_meshVertices.Length];
            var meshTriangleCont = _meshTriangles.Length / 3;
            for (var i = 0; i < meshTriangleCont; i++) {
                var normalTriangleIndex = i * 3;
                var vertexIndexA = _meshTriangles[normalTriangleIndex];
                var vertexIndexB = _meshTriangles[normalTriangleIndex + 1];
                var vertexIndexC = _meshTriangles[normalTriangleIndex + 2];

                var triangleNormal = SurfaceNormal(vertexIndexA, vertexIndexB, vertexIndexC);
                vertexNormals[vertexIndexA] += triangleNormal;
                vertexNormals[vertexIndexB] += triangleNormal;
                vertexNormals[vertexIndexC] += triangleNormal;
            }
            
            var borderTriangleCont = _borderTriangles.Length / 3;
            for (var i = 0; i < borderTriangleCont; i++) {
                var normalTriangleIndex = i * 3;
                var vertexIndexA = _borderTriangles[normalTriangleIndex];
                var vertexIndexB = _borderTriangles[normalTriangleIndex + 1];
                var vertexIndexC = _borderTriangles[normalTriangleIndex + 2];

                var triangleNormal = SurfaceNormal(vertexIndexA, vertexIndexB, vertexIndexC);
                if (vertexIndexA >=0) vertexNormals[vertexIndexA] += triangleNormal;
                if (vertexIndexB >=0) vertexNormals[vertexIndexB] += triangleNormal;
                if (vertexIndexC >=0) vertexNormals[vertexIndexC] += triangleNormal;
            }
            

            for (var i = 0; i < vertexNormals.Length; i++) {
                vertexNormals[i].Normalize();
            }

            return vertexNormals;
        }
        private Vector3 SurfaceNormal(int indexA, int indexB, int indexC) {
            var pointA = (indexA < 0) ? _borderVertices[-indexA - 1] : _meshVertices[indexA];
            var pointB = (indexB < 0) ? _borderVertices[-indexB - 1] : _meshVertices[indexB];
            var pointC = (indexC < 0) ? _borderVertices[-indexC - 1] : _meshVertices[indexC];

            var sideAb = pointB - pointA;
            var sideAc = pointC - pointA;
        
            return Vector3.Cross(sideAb, sideAc).normalized;
        }

        public Mesh CreateMesh() {
            var mesh = new Mesh {
                vertices = _meshVertices,
                normals = CalculateNormals(),
                uv = _uvs,
                triangles = _meshTriangles
            };
            return mesh;
        }
    }
}
