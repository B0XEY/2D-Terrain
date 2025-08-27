using BoxeyUtils;
using BoxeyUtils.Attributes;
using Game.Interfaces;
using Game.Resources.Objects;
using UnityEngine;

namespace Game.Resources {
    public class ResourceNode : MonoBehaviour, IHealthObject {
        private GameObject[] _children;
        
        
        [Header("Settings"), Line]
        [SerializeField, Tooltip("One is dropped ever time the object is hit")] private Item[] hitItems;
        [SerializeField, Tooltip("When the object is fully mined these will drop")] private Item[] breakItems;
        [Space]
        [SerializeField,Tooltip("Resource Nodes Health")] private Vector2Int itemAmount = new (1, 5);
        public void Init(GameObject player) {
            MaxHealth = itemAmount.Random();
            CurrentHealth = MaxHealth;
            _children = new GameObject[transform.childCount];
            for (var i = 0; i < transform.childCount; i++) {
                _children[i] = transform.GetChild(i).gameObject;
            }
            //Test to make sure it's in the resource box
            if (Application.isPlaying) {
                var isInTriggerBox = player.GetComponent<BoxCollider>().bounds.Contains(transform.position);
                SetActive(isInTriggerBox);
            }
        }

        private void SetActive(bool value) {
            foreach (var obj in _children){
                if (obj.activeSelf != value) obj.SetActive(value);
            }
        }

        private void OnTriggerEnter(Collider other) => SetActive(true);
        private void OnTriggerExit(Collider other) => SetActive(false);
        
        //Health
        public float CurrentHealth { get; set; }
        public float MaxHealth { get; set; }
        
        public void Heal(float amount) {
            
        }
        public void Damage(float amount) {
            
        }
        public void Kill() {
            
        }
    }
}
