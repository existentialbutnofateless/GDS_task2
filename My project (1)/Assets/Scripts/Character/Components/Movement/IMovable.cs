using UnityEngine;

namespace StudyProject
{
    public interface IMovable
    {
        public float Speed { get; set; }
        public void Initialize(Character character);
        
        public void Move(Vector3 direction);
        
        public void Rotation(Vector3 direction);
    }
}