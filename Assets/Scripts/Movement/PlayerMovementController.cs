using Stingraye.HOV.Core.ValueWrappers;
using UnityEngine;

namespace Stingraye.HOV.Movement
{
    public class PlayerMovementController : MonoBehaviour, IMovement
    {
        [Header("References")] 
        [SerializeField] private Transform _playerTransform;
        // TODO: Maybe implement an output variable so we don't need to put a monobehaviour reference? This sort of implementation feels coupled...
        [SerializeField] private PlayerFacingController _facingController;
        
        [Header("Input")] 
        // The movement script doesn't necessarily need the reference to the player input handler component itself.
        // We only need the move input variable that it processes.
        [SerializeField] private Vector2ValueWrapper _moveInputVariable;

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
            
            // Communicate movement direction
            // TODO: Convert to movement direction output scriptable object?
            if (_facingController != null)
            {
                _facingController.SetMovementDirection(movementDirection);
            }
            
            // Apply movement
            _playerTransform.Translate(movementDirection * (_moveSpeed * Time.deltaTime), Space.World);
        }
    }
}
