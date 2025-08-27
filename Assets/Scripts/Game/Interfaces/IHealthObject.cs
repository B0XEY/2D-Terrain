using UnityEngine;

namespace Game.Interfaces {
    public interface IHealthObject {
        float CurrentHealth { get; set; }
        float MaxHealth { get; set; }

        void Heal(float amount);
        void Damage(float amount);
        void Kill();
    }
}