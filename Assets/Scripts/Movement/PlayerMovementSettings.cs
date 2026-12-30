using UnityEngine;

namespace Stingraye.HOV.Movement
{
    [CreateAssetMenu(fileName = "PlayerMovementSettings", menuName = "Scriptable Objects/Movement/PlayerMovementSettings")]
    public class PlayerMovementSettings : ScriptableObject
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 10f;
        
        // Properties
        public float MoveSpeed => _moveSpeed;
        public float RotationSpeed => _rotationSpeed;
    }
}