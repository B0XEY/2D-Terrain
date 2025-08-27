using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Unity.Mathematics;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BoxeyUtils {
    public static class HelperFunctions {
        private const string codeWord = "χΓΕρΣΙεζγυΞτΕΨξϑνΠψΝχΓπξΜϒΠμοΘδΧχθ";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void InitializeOnLoad() {
            _camera = null;
        }
        
        private static Camera _camera;
        public static Camera GetCamera {
            get {
                if (_camera == null) _camera = Camera.main; 
                return _camera;
            }
        }

        private static readonly Dictionary<float, WaitForSeconds> waitDictionary = new Dictionary<float, WaitForSeconds>();
        public static WaitForSeconds GetWaitTime(float time) {
            if (waitDictionary.TryGetValue(time, out var wait)) return wait;
            waitDictionary[time] = new WaitForSeconds(time);
            return waitDictionary[time];
        }

        public static Vector2 GetWorldPosOfCanvasElement(RectTransform element) {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(element, element.position, GetCamera, out var result);
            return result;
        }
        
        public static bool GetOrAdd<T>(this GameObject gameObject, out T component) where T : Component {
            if (gameObject.TryGetComponent<T>(out var c)) {
                component = c;
                return true;
            }
            
            component = gameObject.AddComponent<T>();
            return false;
        }
        
        //Extensions
        public static float[] GenerateCurveArray(this AnimationCurve self, int samplePoints) {
            var returnArray = new float[samplePoints];
            for (var j = 0; j < samplePoints; j++) { 
                var t = j / (float)(samplePoints - 1); // Properly normalize between 0 and 1
                returnArray[j] = self.Evaluate(t);            
            }              
            return returnArray;
        }
        public static int ToSeed(this string input) {
            using var md5 = MD5.Create();
            var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            var rawSeed = BitConverter.ToInt32(hash, 0); // Convert first 4 bytes to an int
            
            // Map to range -999999 to 999999
            return (Math.Abs(rawSeed) % 1000000) * (rawSeed < 0 ? -1 : 1);
        }
        
        public static GameObject FindChildWithTag(this GameObject t, string tag) {
            return (from child in t.GetComponentsInChildren<Transform>() where child.CompareTag(tag) select child.gameObject).FirstOrDefault();
        }
        public static GameObject[] FindChildrenWithTag(this GameObject parent, string tag) {
            return parent
                .GetComponentsInChildren<Transform>()
                .Where(child => child.CompareTag(tag))
                .Select(child => child.gameObject)
                .ToArray();
        }
        public static void DeleteChildren(this Transform t) {
            if (Application.isPlaying) foreach (Transform child in t) Object.Destroy(child.gameObject);
            else foreach (Transform child in t) Object.DestroyImmediate(child.gameObject);
        }

        public static T Random<T>(this IList<T> list) => list[UnityEngine.Random.Range(0, list.Count)];

        public static string SplitString(this string s) => string.Join(" ", s.ToCharArray());
        public static float Clamp01(this float input) => Mathf.Clamp01(input);
        public static float Clamp(this float input, float min, float max) => Mathf.Clamp(input, min, max);

        public static Vector2 ToVector2(this Vector3 input) => new Vector2(input.x, input.y);
        public static Vector2 Clamp(this Vector2 input, float min, float max) => new Vector2(Mathf.Clamp(input.y, min, max), Mathf.Clamp(input.y, min, max));
        public static float Random(this Vector2 input) => UnityEngine.Random.Range(input.x , input.y);
        public static int Random(this Vector2Int input) => UnityEngine.Random.Range(input.x , input.y);

        public static Vector3Int ToVector3Int(this Vector3 input) => new Vector3Int((int)input.x, (int)input.y, (int)input.z);
        public static Vector3Int ToVector3Int(this int3 input) => new Vector3Int(input.x, input.y, input.z);
        
        public static Vector3 ToVector3(this float3 input) => new Vector3(input.x, input.y, input.z);
        public static Vector3 MultiplyVector3(Vector3 a, Vector3 b) => new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
        public static Vector3 DivideVector3(Vector3 a, Vector3 b) => new Vector3(a.x / b.x, a.y / b.y, a.z / b.z);
        public static Vector3 Clamp(this Vector3 input, float min, float max) => new Vector3(Mathf.Clamp(input.y, min, max), Mathf.Clamp(input.y, min, max), Mathf.Clamp(input.z, min, max));
        
        public static int3 RoundToInt3(this Vector3 input) => new int3(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y), Mathf.RoundToInt(input.z));
        public static float3 ToFloat3(this Vector3Int input) => new float3(input.x, input.y, input.z);
        public static int3 ToInt3(this Vector3Int input) => new int3(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y), Mathf.RoundToInt(input.z));
        
        public static string GetGuid() =>System.Guid.NewGuid().ToString();
        
        public static List<T> ToList<T>(this IEnumerable<T> array) => Enumerable.ToList(array);

        public static string EncryptDecrypt(this string s) { 
            var modifiedData = "";
            for (var i = 0; i < s.Length; i++) { 
                modifiedData += (char)(s[i] ^ codeWord[i % codeWord.Length]);
            }
            return modifiedData;
        }
    }

    public class Singleton<T> : MonoBehaviour where T : Component {
        public static T Instance { get; private set; }

        protected virtual void Awake() {
            if (Instance == null) {
                Instance = this as T;
            }else {
                Destroy(gameObject);
            }
        }
    }
    public class SingletonPersistent<T> : MonoBehaviour where T : Component {
        public static T Instance { get; private set; }

        protected virtual void Awake() {
            if (Instance == null) {
                Instance = this as T;
                DontDestroyOnLoad(this);
            }else {
                Destroy(gameObject);
            }
        }
    }
}