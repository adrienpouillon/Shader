using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using static SearchComponent;

public class BrainComponent : MonoBehaviour
{
    [Header("Input References")]
    [SerializeField] InputActionReference _moveInput;
    [SerializeField] InputActionReference _jumpInput;
    [SerializeField] InputActionReference _attackMeleeInput;
    [SerializeField] InputActionReference _attackRangeInput1;
    [SerializeField] InputActionReference _attackRangeInput2;
    [SerializeField] InputActionReference _interactInput;
    [SerializeField] InputActionReference _dashInput;
    [SerializeField] InputActionReference _breakInput;

    [Header("Component Required")]
    [SerializeField] Camera _cam;
    [SerializeField] Movement _movement;
    [SerializeField] Jump _jump;
    [SerializeField] AttackMeleeComponent _attackMelee;
    [SerializeField] AttackRangeComponent _attackRange1;
    [SerializeField] AttackRangeComponent _attackRange2;
    [SerializeField] Interactor _interactor;
    [SerializeField] DashComponent _dash;
    [SerializeField] BreakMenu _break;
    [SerializeField] ComboAttack _combo;

    [Header("Component optionnel")]
    [SerializeField] Animator _animator;
    private bool HasAnimator => _animator != null;
    //[SerializeField, EnableIf(nameof(HasAnimator))] string nameStringAttackMelee;
    [SerializeField, EnableIf(nameof(HasAnimator))] string nameStringAttackRange1;
    [SerializeField, EnableIf(nameof(HasAnimator))] string nameStringAttackRange2;

    Vector3 _joystickDirection;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        if (_animator == null) { _animator = null; }


        _moveInput.action.started += MoveUpdate;
        _moveInput.action.performed += MoveUpdate;
        _moveInput.action.canceled += MoveStop;

        //_attackMeleeInput.action.started += AttackMeleeUpdate;
        //_attackMeleeInput.action.performed += AttackMeleeUpdate;
        //_attackMeleeInput.action.canceled += AttackMeleeStop;
        _attackMeleeInput.action.started += AttackMeleeUpdate;

        _attackRangeInput1.action.started += AttackRangeUpdate1;
        _attackRangeInput1.action.performed += AttackRangeUpdate1;
        _attackRangeInput1.action.canceled += AttackRangeStop1;

        _attackRangeInput2.action.started += AttackRangeUpdate2;
        _attackRangeInput2.action.performed += AttackRangeUpdate2;
        _attackRangeInput2.action.canceled += AttackRangeStop2;

        _jumpInput.action.started += JumpUpdate;
        _jumpInput.action.canceled += JumpStop;

        _interactInput.action.started += InteractUpdate;
        _interactInput.action.canceled += InteractStop;

        _dashInput.action.started += DashUpdate;

        _breakInput.action.started += ToggleBreak;
    }

    void OnDestroy()
    {
        _moveInput.action.started -= MoveUpdate;
        _moveInput.action.performed -= MoveUpdate;
        _moveInput.action.canceled -= MoveStop;

        _attackMeleeInput.action.started -= AttackMeleeUpdate;
        //_attackMeleeInput.action.started -= AttackMeleeUpdate;
        //_attackMeleeInput.action.performed -= AttackMeleeUpdate;
        //_attackMeleeInput.action.canceled -= AttackMeleeStop;

        _attackRangeInput1.action.started -= AttackRangeUpdate1;
        _attackRangeInput1.action.performed -= AttackRangeUpdate1;
        _attackRangeInput1.action.canceled -= AttackRangeStop1;

        _attackRangeInput2.action.started -= AttackRangeUpdate2;
        _attackRangeInput2.action.performed -= AttackRangeUpdate2;
        _attackRangeInput2.action.canceled -= AttackRangeStop2;

        _jumpInput.action.started -= JumpUpdate;
        _jumpInput.action.canceled -= JumpStop;

        _interactInput.action.started -= InteractUpdate;
        _interactInput.action.canceled -= InteractStop;

        _dashInput.action.started -= DashUpdate;

        _breakInput.action.started -= ToggleBreak;
    }

    private void Reset()
    {
        //nameStringAttackMelee = "Is Attacking";
        nameStringAttackRange1 = "Is Attacking";
        nameStringAttackRange2 = "Is Attacking";

        _cam = GetComponentInParent<Camera>();
        _movement = SearchWithParentRigidbody<Movement>(gameObject);
        _jump = SearchWithParentRigidbody<Jump>(gameObject);
        _attackMelee = SearchWithParentRigidbody<AttackMeleeComponent>(gameObject);
        _interactor = SearchWithParentRigidbody<Interactor>(gameObject);
        _dash = SearchWithParentRigidbody<DashComponent>(gameObject);
        _break = SearchWithParentRigidbody<BreakMenu>(gameObject);
    }


    // Move
    void MoveUpdate(InputAction.CallbackContext obj)
    {
        _joystickDirection = obj.ReadValue<Vector2>();
        _joystickDirection = new Vector3(_joystickDirection.x, 0f, _joystickDirection.y);
    }
    void MoveStop(InputAction.CallbackContext obj)
    {
        _joystickDirection = Vector3.zero;
    }

    // Jump
    void JumpUpdate(InputAction.CallbackContext obj)
    {
        _jump.wantToJump = true;
    }
    void JumpStop(InputAction.CallbackContext obj)
    {
        _jump.wantToJump = false;
    }

    // Dash
    void DashUpdate(InputAction.CallbackContext obj)
    {
        _dash?.Dash();
    }


    // Attack Melee
    void AttackMeleeUpdate(InputAction.CallbackContext obj)
    {
        //_attackMelee.WantToAttack = true;
        //_animator?.SetBool(nameStringAttackMelee, true);
         _combo?.RequestAttack();
    }
    /*void AttackMeleeStop(InputAction.CallbackContext obj)
    {
        _attackMelee.WantToAttack = false;
        _animator?.SetBool(nameStringAttackMelee, false);
    }*/

    // Attack Range
    void AttackRangeUpdate1(InputAction.CallbackContext obj)
    {
        _attackRange1.WantToAttack = true;
        _animator?.SetBool(nameStringAttackRange1, true);
    }
    void AttackRangeStop1(InputAction.CallbackContext obj)
    {
        _attackRange1.WantToAttack = false;
        _animator?.SetBool(nameStringAttackRange1, false);
    }

    void AttackRangeUpdate2(InputAction.CallbackContext obj)
    {
        _attackRange2.WantToAttack = true;
        _animator?.SetBool(nameStringAttackRange2, true);
    }
    void AttackRangeStop2(InputAction.CallbackContext obj)
    {
        _attackRange2.WantToAttack = false;
        _animator?.SetBool(nameStringAttackRange2, false);
    }


    // Interact
    void InteractUpdate(InputAction.CallbackContext obj)
    {
        _interactor.WantToInteract = true;
    }

    void InteractStop(InputAction.CallbackContext obj)
    {
        _interactor.WantToInteract = false;
    }
    void ToggleBreak(InputAction.CallbackContext obj)
    {
        _break.SetPaused(!_break._isPaused);
        return;
    }

    void Update()
    {

        Vector3 directionFinale = _joystickDirection;
        Vector3 f = _cam.transform.forward;
        f.y = 0f;
        f.Normalize();

        Vector3 r = _cam.transform.right;
        r.Normalize();
        // Calcul de la direction finale
        Vector3 dir = (f * directionFinale.z) + (r * directionFinale.x);
        
        if (_combo != null && _combo.LockMovement) dir = Vector3.zero;
        
        _movement.Direction = dir;
        
        if (_break != null && _break._isPaused)
        {
            _movement.Direction = Vector3.zero;
            return;
        }
    }
}
