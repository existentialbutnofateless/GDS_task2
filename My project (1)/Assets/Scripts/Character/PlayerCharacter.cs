using UnityEngine;

namespace StudyProject
{
    public class PlayerCharacter : Character
    {
        // Ссылка на интерфейс ввода
        private IInputService _inputService;

        public override void Start()
        {
            base.Start();
            
            LiveComponent = new PlayerLiveComponent();
            
            _inputService = new KeyboardInput();
        }
        
        public override void Update()
        {
            if (!LiveComponent.IsAlive)
                return;
            
            Vector3 movementVector = _inputService.GetInputDirection();

            MovableComponent.Move(movementVector);
            MovableComponent.Rotation(movementVector);
        }
    }
}