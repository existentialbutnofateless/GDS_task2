using System;
using UnityEngine;

namespace StudyProject
{
    public class PlayerLiveComponent : ILiveComponent
    {
        public event Action OnDeath;
        
        private float _health;

        public bool IsAlive => Health > 0;
        public int MaxHealth => 50;

        public float Health
        {
            get => _health;
            private set
            {
                _health = value;
                if (_health > MaxHealth)
                    _health = MaxHealth;
                if (_health <= 0)
                {
                    _health = 0;
                    SetDeath();
                }
            }
        }

        public PlayerLiveComponent()
        {
            _health = MaxHealth;
        }

        public void GetDamage(int damage)
        {
            Health -= damage;
            Debug.Log($"I've got damaged by {damage}. My health is {Health}/{MaxHealth} now!");
        }

        private void SetDeath()
        {
            OnDeath?.Invoke();
        }
    }
}