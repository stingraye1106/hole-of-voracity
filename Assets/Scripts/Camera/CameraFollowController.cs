using UnityEngine;

namespace Stingraye.HOV.Camera
{
    public class CameraFollowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private Transform _cameraTransform;

        // TODO: Camera settings = separate scriptable object for source of truth config
        [Header("Follow Settings")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 10f, -7f);
        [SerializeField] private float _smoothTime = 0.2f;
        
        private Vector3 _currentVelocity;
        private Quaternion _initialRotation;
        
        private void Awake()
        {
            if (_cameraTransform == null)
            {
                Debug.LogError("[CameraFollowController] No camera transform assigned.");
                return;
            }
            
            _initialRotation = _cameraTransform.rotation;
        }

        private void LateUpdate()
        {
            FollowPlayer();
        }

        private void FollowPlayer()
        {
            if (_playerTransform == null)
            {
                Debug.LogError("[CameraFollowController] No player transform assigned.");
                return;
            }
            
            if (_cameraTransform == null)
            {
                Debug.LogError("[CameraFollowController] No camera transform assigned.");
                return;
            }
            
            Vector3 targetPosition = _playerTransform.position + _offset;

            _cameraTransform.position = Vector3.SmoothDamp(
                _cameraTransform.position,
                targetPosition,
                ref _currentVelocity,
                _smoothTime
            );

            _cameraTransform.rotation = _initialRotation;
        }
    }
}
