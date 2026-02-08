using UnityEngine;

namespace StudyProject
{
    public class CharacterData : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _defaultSpeed;
        [SerializeField] private Transform _characterTransform;
        [SerializeField] private CharacterController _characterController;

        public float DefaultSpeed => _defaultSpeed;
        public Transform CharacterTransform => _characterTransform;
        public CharacterController CharacterController => _characterController;
    }
}