using System;
using BoxeyUtils.Attributes;
using UnityEngine;

namespace Procedural.Utils {
    [CreateAssetMenu(fileName = "New World", menuName = "Data/World Settings", order = 0)]
    public class WorldSettings : ScriptableObject {
        public enum Difficulty {
            easy,
            normal,
            hard,
            extreme,
            death
        }
        [Header("Noise Settings"), Line] 
        [SerializeField] private float noiseScale = 5;
        [SerializeField, Range(0,8f)] private int octaves = 3;
        [SerializeField, Range(0,1f)] private float persistance = .5f;
        [SerializeField, Range(1f,5f)] private float lacunarity = 1;
        [SerializeField] private Vector2 offset;
        [Space]
        [SerializeField] private float heightMultiplier;
        [SerializeField] private AnimationCurve heightCurve;
        
        [Header("Difficulty Settings"), Line] 
        [SerializeField, Label("Difficulty")] private Difficulty difficulty;
        [SerializeField] private Vector2 waterAmount = new Vector2(100, 250);
        [SerializeField] private int maxResourceNodes = 25;
        [SerializeField, Range(0,1f)] private float resourceNodeSpawnChance = .7f;
        [SerializeField] private GameObject[] resources;
       
        [Header("Visual Settings"), Line] 
        [SerializeField] private TimeSettings daySettings;
        [SerializeField] private TimeSettings nightSettings;
        [SerializeField] private Material worldMaterial;
        [Space]
        [SerializeField] private int foliageAmount;
        [SerializeField] private GameObject[] foliageObjects;

        public float NoiseScale => noiseScale;
        public int Octaves => octaves;
        public float Persistance => persistance;
        public float Lacunarity => lacunarity;
        public Vector2 Offset => offset;
        public float HeightMultiplier => heightMultiplier;
        public AnimationCurve HeightCurve => heightCurve;

        public Difficulty GameDifficulty => difficulty;
        public Vector2 WaterAmount => waterAmount;
        public int MaxResourceNodes => maxResourceNodes;
        public float ResourceNodeSpawnChance => resourceNodeSpawnChance;
        public GameObject[] Resources => resources;

        public TimeSettings DaySettings => daySettings;
        public TimeSettings NightSettings => nightSettings;
        public Material WorldMaterial => worldMaterial;
        public int FoliageAmount => foliageAmount;
        public GameObject[] FoliageObjects => foliageObjects;
    }
    [Serializable]
    public class TimeSettings {
        [SerializeField] private int timeLength = 600;
        [SerializeField, MinMaxSlider(0,1f)] private Vector2 windAmount = new Vector2(0,1);

        public int TimeLength => timeLength;
        public Vector2 WindAmount => windAmount;
    }
}