using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StudyProject {
    public interface IAttackComponent {
        public int Damage { get; }

        public void Initialize(Character character);

        public void MakeDamage(Character damageTarget);
    }
}