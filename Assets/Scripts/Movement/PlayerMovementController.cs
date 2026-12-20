using Stingraye.HOV.Core.ValueWrappers;
using UnityEngine;

namespace Stingraye.HOV.Movement
{
    public class PlayerMovementController : MonoBehaviour, IMovement
    {
        [Header("References")] 
        [SerializeField] private Transform _playerTransform;
        
        [Header("Input")] 
        // The movement script doesn't necessarily need the reference to the player input handler component itself.
        // We only need the move input variable that it processes.
        [SerializeField] private Vector2ValueWrapper _moveInputVariable;
        
        [Header("Output")]
        // Some components would need to read the move direction from this component.
        // This removes the need to couple some components.
        [SerializeField] private Vector3ValueWrapper _movementDirectionVariable;

        [Header("Movement Settings")] 
        // TODO: Add dedicated movement settings scriptable object to serve as a singular source of truth for player movement
        [SerializeField] private float _moveSpeed = 5f;

        private void Update()
        {
            Move();
        }

        public void Move()
        {
            // Null guard if move input variable is not assigned in the component.
            if (_moveInputVariable == null)
            {
                Debug.LogError("[PlayerMovement] No move input variable object configured.");
                return;
            }

            // Null guard if player transform is not assigned in the component.
            if (_playerTransform == null)
            {
                Debug.LogError("[PlayerMovement] No player object configured.");
                return;
            }
            
            // Processing of movement
            var input = _moveInputVariable.Value;
            var movementDirection = new Vector3(input.x, 0, input.y).normalized;
            
            // Apply movement
            _playerTransform.Translate(movementDirection * (_moveSpeed * Time.deltaTime), Space.World);

            // Processing of movement direction to be used for other components
            if (_movementDirectionVariable == null)
            {
                Debug.LogError("[PlayerMovement] No movement direction variable object configured.");
                return;
            }
            _movementDirectionVariable.Value = movementDirection;
        }
    }
}
