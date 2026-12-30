using UnityEngine;

namespace Stingraye.HOV.Camera
{
    public class CameraFollowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private Transform _cameraTransform;
        
        [Header("Follow Settings")]
        [SerializeField] private CameraFollowSettings _cameraFollowSettings;
        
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
            
            if (_cameraFollowSettings == null)
            {
                Debug.LogError("[CameraFollowController] No camera follow settings assigned.");
                return;
            }
            
            Vector3 targetPosition = _playerTransform.position + _cameraFollowSettings.CameraOffset;

            _cameraTransform.position = Vector3.SmoothDamp(
                _cameraTransform.position,
                targetPosition,
                ref _currentVelocity,
                _cameraFollowSettings.SmoothTime
            );

            _cameraTransform.rotation = _initialRotation;
        }
    }
}