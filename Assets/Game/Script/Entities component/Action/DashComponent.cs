using UnityEngine;

public class DashComponent : MonoBehaviour
{
    [SerializeField] Transform _target;

    [SerializeField] float _dashDistance = 5f;
    public float _dashDuration = 0.15f;
    public float _dashCooldown = 3f;

    Vector3 _dashDirection;
    public float _dashTimer;       
    public float _cooldownTimer;          
    bool _isDashing;

    public bool IsDashing => _isDashing;

    public void Dash()
    {
        if (_isDashing || _cooldownTimer > 0f)
            return;

        _dashDirection = _target.transform.forward;
        _dashTimer = _dashDuration;    
        _isDashing = true;
    }

    void Update()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
        }

        if (!_isDashing)
            return;

        float dashSpeed = _dashDistance / _dashDuration;
        _target.Translate(_dashDirection * dashSpeed * Time.deltaTime, Space.World);

        _dashTimer -= Time.deltaTime;
        if (_dashTimer <= 0f)
        {
            _isDashing = false;
            _cooldownTimer = _dashCooldown;   
        }
    }
}