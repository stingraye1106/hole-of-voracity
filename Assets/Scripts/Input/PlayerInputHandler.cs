using Stingraye.HOV.Core.ValueWrappers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stingraye.HOV.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        // Getting the input from the movement
        [Header("Input")]
        [SerializeField] private InputActionReference _movementInputActionReference;
        
        // Extracting the output after handling it.
        // Publicly accessible movement input
        [SerializeField] private Vector2ValueWrapper _moveInputVariable;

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
            _moveInputVariable.Value = _movementInputActionReference.action.ReadValue<Vector2>();
        }
    }
}
