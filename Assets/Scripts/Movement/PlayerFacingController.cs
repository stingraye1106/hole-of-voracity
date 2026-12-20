using UnityEngine;

namespace Stingraye.HOV.Movement
{
    public class PlayerFacingController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _playerTransform;

        [Header("Rotation Settings")]
        // TODO: Player movement settings scriptable object
        [SerializeField] private float _rotationSpeed = 10f;
        
        private Vector3 _movementDirection;
        
        private void Update()
        {
            RotateTowardsMovement();
        }
        
        private void RotateTowardsMovement()
        {
            if (_playerTransform == null)
                return;

            // Ignore movement input when standing still.
            if (_movementDirection.sqrMagnitude < 0.001f)
                return;

            // Calculate target rotation.
            Quaternion targetRotation = Quaternion.LookRotation(
                _movementDirection,
                Vector3.up
            );

            // Smoothly rotate toward movement direction.
            _playerTransform.rotation = Quaternion.Slerp(
                _playerTransform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );
        }
        
        public void SetMovementDirection(Vector3 direction)
        {
            _movementDirection = direction;
        }
    }
}
