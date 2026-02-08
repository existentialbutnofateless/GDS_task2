using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StudyProject
{
    public class CharacterAttackComponent : IAttackComponent
    {
        private readonly int _lockDamageTimeMax = 1;
        private float _lockDamageTime = 0;

        private CharacterData _characterData;
        
        public int Damage => 5;


        public void Initialize(Character character)
        {
            _characterData = character.Data;
        }
        
        public void MakeDamage(Character damageTarget) {
            if (_lockDamageTime > 0)
            {
                _lockDamageTime -= Time.deltaTime;
                return;
            }
            
            if (damageTarget == null || damageTarget.LiveComponent == null)
                return;

            if (!damageTarget.LiveComponent.IsAlive)
                return;
            
            if (Vector3.Distance(damageTarget.transform.position,
                    _characterData.CharacterController.transform.position) > 3)
            {
                return;
            }
            
            damageTarget.LiveComponent.GetDamage(Damage);
            _lockDamageTime = _lockDamageTimeMax;
        }
    }
}