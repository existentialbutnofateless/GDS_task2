using UnityEngine;

namespace StudyProject
{
    public abstract class Character : MonoBehaviour
    {
        [SerializeField] protected CharacterData _characterData;
        
        // Открываем доступ к CharacterData для компонентов (через свойство)
        public CharacterData Data => _characterData;
        
        public IMovable MovableComponent { get; protected set; }
        public ILiveComponent LiveComponent { get; protected set; }
        public IAttackComponent AttackComponent { get; protected set; }

        public virtual void Start()
        {
            if (_characterData == null)
                _characterData = GetComponent<CharacterData>();

            MovableComponent = new CharacterMovementComponent();
            
            // ПУНКТ 3: Передаем 'this' (сам класс Character), а не data
            MovableComponent.Initialize(this); 
        }
        
        public abstract void Update();
    }
}