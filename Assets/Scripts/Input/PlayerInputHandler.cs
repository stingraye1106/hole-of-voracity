using UnityEngine;
using UnityEngine.InputSystem;

namespace Stingraye.HOV
{
    public class PlayerInputHandler : MonoBehaviour
    {
        // Getting the input from the movement
        [Header("Input")]
        [SerializeField] private InputActionReference _movementInputActionReference;
        
        // Extracting the output after handling it.
        // Publicly accessible movement input
        // TODO: ScriptableObject implementation instead
        public Vector2 MoveInput { get; private set; }

        private void OnEnable()
        {
            _movementInputActionReference?.action.Enable();
        }

        private void OnDisable()
        {
            _movementInputActionReference?.action.Disable();
        }

        private void Update()
        {
            ProcessMovementInput();
        }

        private void ProcessMovementInput()
        {
            // TODO: Write the vector2 float into a scriptable object that holds a vector2 value.
            MoveInput = _movementInputActionReference.action.ReadValue<Vector2>();
        }
    }
}
