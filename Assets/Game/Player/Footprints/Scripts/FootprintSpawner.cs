using UnityEngine;

public class FootprintSpawner : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] Footprint _footprintPrefab;
    [SerializeField] Transform _footprintParentReceptor;

    [Header("Références Optionnal")]
    [SerializeField] Transform _target;

    [Header("Pas")]
    [SerializeField] float _stepDistance = 0.6f;
    [SerializeField] float _footSpacing = 0.12f;

    [Header("Détection du sol")]
    [SerializeField] LayerMask _groundLayers = ~0;
    [SerializeField] float _rayStartHeight = 0.5f;
    [SerializeField] float _groundCheckDistance = 0.2f;
    [SerializeField] float _surfaceOffset = 0.01f;

    [Header("Sécurité")]
    [SerializeField] float _teleportThreshold = 2f;

    Vector3 _lastPosition;         
    float _distanceSinceLastStep; 
    bool _isLeftFoot;              

    void OnEnable()
    {
        if (_target == null) _target = transform;
        _lastPosition = _target.position;
        _distanceSinceLastStep = 0f;
    }

    void Update()
    {
        Vector3 currentPosition = _target.position;
        Vector3 delta = currentPosition - _lastPosition;
        delta.y = 0f; // Un saut sur place ne doit pas compter comme un pas
        _lastPosition = currentPosition;

        float moved = delta.magnitude;
        
        if (moved > _teleportThreshold)
        {
            _distanceSinceLastStep = 0f;
            return;
        }
        
        _distanceSinceLastStep += moved;
        
        if (_distanceSinceLastStep < _stepDistance) return;
        
        if (TrySpawnFootprint())
        {
            _distanceSinceLastStep -= _stepDistance;
            _isLeftFoot = !_isLeftFoot; // On change de pied
        }
        else
        {
            _distanceSinceLastStep = _stepDistance;
        }
    }
    
    bool TrySpawnFootprint()
    {
        Vector3 forward = _target.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f) return false;
        forward.Normalize();
        
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        
        float side = _isLeftFoot ? -1f : 1f;
        Vector3 footPosition = _target.position + right * (_footSpacing * side);
        
        Vector3 rayOrigin = footPosition + Vector3.up * _rayStartHeight;
        float rayLength = _rayStartHeight + _groundCheckDistance;

        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rayLength,
                             _groundLayers, QueryTriggerInteraction.Ignore))
        {
            return false;
        }
        
        Vector3 forwardOnGround = Vector3.ProjectOnPlane(forward, hit.normal).normalized;
        Quaternion rotation = Quaternion.LookRotation(-hit.normal, forwardOnGround);

        Vector3 position = hit.point + hit.normal * _surfaceOffset;
        
        Instantiate(_footprintPrefab, position, rotation, _footprintParentReceptor);
        return true;
    }
    
    void OnDrawGizmosSelected()
    {
        Transform t = _target != null ? _target : transform;
        Vector3 right = t.right;
        Gizmos.color = Color.cyan;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 origin = t.position + right * (_footSpacing * side) + Vector3.up * _rayStartHeight;
            Gizmos.DrawLine(origin, origin + Vector3.down * (_rayStartHeight + _groundCheckDistance));
        }
    }
}