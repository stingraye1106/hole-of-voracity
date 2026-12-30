using Stingraye.HOV.Core.ValueWrappers;
using UnityEngine;

namespace Stingraye.HOV.Movement
{
    public class PlayerFacingController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _playerTransform;

        [Header("Input")] 
        [SerializeField] private Vector3ValueWrapper _movementDirectionVariable;
        
        [Header("Rotation Settings")]
        [SerializeField] private PlayerMovementSettings _playerMovementSettings;
        
        private void Update()
        {
            RotateTowardsMovement();
        }
        
        private void RotateTowardsMovement()
        {
            if (_playerTransform == null)
            {
                Debug.LogError("[PlayerFacingController] No player transform assigned.");
                return;
            }

            if (_movementDirectionVariable == null)
            {
                Debug.LogError("[PlayerFacingController] No movement direction variable assigned.");
                return;
            }
            
            if (_playerMovementSettings == null)
            {
                Debug.LogError("[PlayerFacingController] No player movement settings assigned.");
                return;
            }
            
            var movementDirection = _movementDirectionVariable.Value;
            
            // Ignore movement input when standing still.
            if (movementDirection.sqrMagnitude < 0.001f)
                return;

            // Calculate target rotation.
            Quaternion targetRotation = Quaternion.LookRotation(
                movementDirection,
                Vector3.up
            );

            // Smoothly rotate toward movement direction.
            _playerTransform.rotation = Quaternion.Slerp(
                _playerTransform.rotation,
                targetRotation,
                _playerMovementSettings.RotationSpeed * Time.deltaTime
            );
        }
    }
}
