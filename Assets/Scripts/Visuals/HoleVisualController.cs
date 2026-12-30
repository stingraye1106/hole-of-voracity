using UnityEngine;

namespace Stingraye.HOV.Visuals
{
    public class HoleVisualController : MonoBehaviour
    {
        private const float INTERIOR_OFFSET = 0.0005f;
        
        [Header("Geometry")]
        [SerializeField, Min(0.01f)] private float _radius = 0.5f;
        [SerializeField, Range(0.5f, 0.99f)] private float _interiorRadiusRatio = 0.9f;
        [SerializeField, Range(0.01f, 0.5f)] private float _wallDepthRatio = 0.08f;
        [SerializeField, Range(3, 128)] private int _radialSegments = 64;
        [SerializeField, Range(1, 16)] private int _wallRings = 8;

        [Header("Materials")]
        [SerializeField] private Material _innerWallMaterial;
        [SerializeField] private Material _interiorMaterial;

        private MeshFilter _wallMeshFilter;
        private MeshFilter _interiorMeshFilter;
        private Mesh _wallMesh;
        private Mesh _interiorMesh;
        private float _meshBaseRadius;

        public float Radius => _radius;

        private void Awake()
        {
            Initialize();
            _meshBaseRadius = _radius;
            Rebuild();
        }

        private void Initialize()
        {
            var wall = CreateChild("InnerWall");
            var interior = CreateChild("Interior");

            _wallMeshFilter = wall.gameObject.AddComponent<MeshFilter>();

            var wallRenderer = wall.gameObject.AddComponent<MeshRenderer>();

            wallRenderer.sharedMaterial = _innerWallMaterial;
            wallRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            _interiorMeshFilter = interior.gameObject.AddComponent<MeshFilter>();

            var interiorRenderer = interior.gameObject.AddComponent<MeshRenderer>();

            interiorRenderer.sharedMaterial = _interiorMaterial;
            interiorRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            interiorRenderer.receiveShadows = false;
        }

        private Transform CreateChild(string childName)
        {
            var child = transform.Find(childName);

            if (child == null)
            {
                var childObject = new GameObject(childName);
                child = childObject.transform;
                child.SetParent(transform, false);
            }

            child.localPosition = Vector3.zero;
            child.localRotation = Quaternion.identity;
            child.localScale = Vector3.one;

            return child;
        }
        
        public void SetRadius(float radius)
        {
            _radius = Mathf.Max(0.01f, radius);
            var scale = _radius / _meshBaseRadius;
            var scaleVector = Vector3.one * scale;
            _wallMeshFilter.transform.localScale = scaleVector;
            _interiorMeshFilter.transform.localScale = scaleVector;
        }

        public void Rebuild()
        {
            if (_wallMeshFilter == null ||
                _interiorMeshFilter == null)
            {
                return;
            }

            DestroyMeshes();
            
            _wallMesh = GenerateInnerWallMesh();
            _interiorMesh = GenerateInteriorMesh();
            
            _wallMeshFilter.sharedMesh = _wallMesh;
            _interiorMeshFilter.sharedMesh = _interiorMesh;
        }

        private Mesh GenerateInnerWallMesh()
        {
            var vertexCount = (_wallRings + 1) * (_radialSegments + 1);
            var vertices = new Vector3[vertexCount];
            var triangles = new int[_wallRings * _radialSegments * 6];
            var innerRadius = _radius * _interiorRadiusRatio;
            var wallDepth = _radius * _wallDepthRatio;

            for (var ring = 0; ring <= _wallRings; ring++)
            {
                var t = (float)ring / _wallRings;

                // Smooth transition from ground level to the recessed interior.
                var smoothT = t * t * (3f - 2f * t);
                var currentRadius = Mathf.Lerp(_radius, innerRadius, t);
                var currentHeight = -wallDepth * smoothT;

                for (var segment = 0; segment <= _radialSegments; segment++)
                {
                    var angle = (float)segment / _radialSegments * Mathf.PI * 2f;
                    var index = ring * (_radialSegments + 1) + segment;

                    vertices[index] = new Vector3(Mathf.Cos(angle) * currentRadius, currentHeight, Mathf.Sin(angle) * currentRadius);
                }
            }

            var triangleIndex = 0;
            for (var ring = 0; ring < _wallRings; ring++)
            {
                for (var segment = 0; segment < _radialSegments; segment++)
                {
                    var current = ring * (_radialSegments + 1) + segment;
                    var next = current + _radialSegments + 1;

                    // Winding order: visible from above.
                    triangles[triangleIndex++] = current;
                    triangles[triangleIndex++] = next;
                    triangles[triangleIndex++] = current + 1;

                    triangles[triangleIndex++] = current + 1;
                    triangles[triangleIndex++] = next;
                    triangles[triangleIndex++] = next + 1;
                }
            }

            var mesh = new Mesh
            {
                name = "Hole Inner Wall",
                vertices = vertices,
                triangles = triangles
            };

            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private Mesh GenerateInteriorMesh()
        {
            var innerRadius = _radius * _interiorRadiusRatio;
            var wallDepth = _radius * _wallDepthRatio;
            var interiorHeight = -wallDepth - INTERIOR_OFFSET;
            var vertices = new Vector3[_radialSegments + 1];
            var triangles = new int[_radialSegments * 3];

            vertices[0] = new Vector3(0f, interiorHeight, 0f);

            for (var segment = 0; segment < _radialSegments; segment++)
            {
                var angle = (float)segment / _radialSegments * Mathf.PI * 2f;

                vertices[segment + 1] = new Vector3(Mathf.Cos(angle) * innerRadius, interiorHeight, Mathf.Sin(angle) * innerRadius);
            }

            var triangleIndex = 0;
            
            for (var segment = 0; segment < _radialSegments; segment++)
            {
                var current = segment + 1;
                var next = (segment + 1) % _radialSegments + 1;

                // Upward-facing triangles.
                triangles[triangleIndex++] = 0;
                triangles[triangleIndex++] = next;
                triangles[triangleIndex++] = current;
            }

            var mesh = new Mesh
            {
                name = "Hole Interior",
                vertices = vertices,
                triangles = triangles
            };

            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private void DestroyMeshes()
        {
            if (_wallMesh != null)
            {
                Destroy(_wallMesh);
                _wallMesh = null;
            }

            if (_interiorMesh == null) return;
            
            Destroy(_interiorMesh);
            _interiorMesh = null;
        }

        private void OnDestroy()
        {
            DestroyMeshes();
        }
    }
}