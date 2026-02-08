using UnityEngine;

namespace StudyProject
{
    public class EnemyCharacter : Character
    {
        [SerializeField] private Character _targetCharacter;
        [SerializeField] private AiState _aiState;
        private const float AttackRange = 3f;

        public override void Start()
        {
            if (_targetCharacter == null)
            {
                _targetCharacter = FindObjectOfType<PlayerCharacter>();
            }
            
            base.Start();
            
            LiveComponent = new EnemyLiveComponent();
            
            AttackComponent = new CharacterAttackComponent();

            AttackComponent.Initialize(this);
        }
        
        public override void Update()
        {
            switch (_aiState)
            {
                case AiState.None:
                    break;
                    
                case AiState.MoveToTarget:
                    Move();
                    break;
                    
                case AiState.Attack:
                    Attack();
                    break;
            }
        }

        private void Move()
        {
            Vector3 direction = _targetCharacter.transform.position - _characterData.CharacterTransform.position;
            direction.Normalize();
            
            MovableComponent.Move(direction);
            MovableComponent.Rotation(direction);
        
            float dist = Vector3.Distance(_targetCharacter.transform.position, _characterData.CharacterController.transform.position);
            
            if (dist <= AttackRange)
            {
                _aiState = AiState.Attack;
            }
        }

        private void Attack()
        {
            AttackComponent.MakeDamage(_targetCharacter);
            float dist = Vector3.Distance(_targetCharacter.transform.position, _characterData.CharacterController.transform.position);
            
            if (dist > AttackRange)
            {
                _aiState = AiState.MoveToTarget;
            }
        }
    }
}