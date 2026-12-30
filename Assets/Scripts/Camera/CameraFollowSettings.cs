using UnityEngine;

namespace Stingraye.HOV.Camera
{
    [CreateAssetMenu(fileName = "CameraFollowSettings", menuName = "Scriptable Objects/Camera/CameraFollowSettings")]
    public class CameraFollowSettings : ScriptableObject
    {
        // Variables
        [Header("Follow Settings")]
        [SerializeField] private Vector3 _cameraOffset = new Vector3(0f, 10f, -7f);
        [SerializeField] private float _smoothTime = 0.2f;
        
        // Properties
        public Vector3 CameraOffset => _cameraOffset;
        public float SmoothTime => _smoothTime;
    }
}