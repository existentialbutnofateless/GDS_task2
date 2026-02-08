using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StudyProject
{
    public class EnemyLiveComponent : ILiveComponent
    {
        public event Action OnDeath;

        private float _health;

        
        public bool IsAlive => Health > 0;
        public int MaxHealth => 10;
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
                    OnDeath?.Invoke();
                }
            }
        } 
        
        public EnemyLiveComponent()
        {
            _health = MaxHealth;
        }
        
        public void GetDamage(int damage)
        {
            Health -= damage * 1000;
        }
    }
}