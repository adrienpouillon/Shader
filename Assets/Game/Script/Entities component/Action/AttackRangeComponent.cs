using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.Events;
using static Creator;

public class AttackRangeComponent : MonoBehaviour
{
    bool _wantToAttack;
    bool _isAttacking = false;

    [Header("Config")]
    [SerializeField] GameObject _prefabObject;
    [SerializeField] Vector3 _speedObject;
    [SerializeField] int _damageObject;
    [SerializeField] float _attackSpeed;

    [Header("Player config")]
    [SerializeField] bool _useInputController;

    [Header("Component Required")]
    [SerializeField] Clock _clock;
    [SerializeField] Transform _objectParentReceptor;

    [Header("Component Optionnal")]
    [SerializeField] Transform _transformOffsetPosScale;
    [SerializeField] bool _useForwardToOffsetRot;
    [SerializeField] Transform _transformOffsetRot;

    private bool HasIAController => _useInputController == false;
    [SerializeField, EnableIf(nameof(HasIAController))] Animator _animator;
    private bool HasAnimator => _animator != null;
    [SerializeField, EnableIf(nameof(HasAnimator))] string _nameAttackAnimator;

    [SerializeField] UnityEvent _onAttackEvent;

    public Action OnTrySpawn;
    public Action<GameObject/*instanceCreate*/> OnSpawnObject;
    public Action OnSpawn;


    public bool WantToAttack
    {
        get => _wantToAttack;
        set => _wantToAttack = value;
    }
    void Reset()
    {
        _speedObject = new Vector3(1f, 1f, 1f);
        _damageObject = 1;
        _attackSpeed = 1f;
        _clock = GetComponent<Clock>();
        _animator = GetComponent<Animator>();

        _nameAttackAnimator = "Is Attacking";
    }

    void Awake()
    {
        _wantToAttack = false;
        if (_animator == null) _animator = null;

        if (_nameAttackAnimator.Length < 2) _nameAttackAnimator = "";

        if (_transformOffsetPosScale == null) _transformOffsetPosScale = null;
        if (_transformOffsetRot == null) _transformOffsetRot = null;
    }

    void Start()
    {

    }
    void Update()
    {
        UpdateAnimation();
        TrySpawn();
    }

    void UpdateAnimation()
    {
        if (_nameAttackAnimator == "") return;

        if (_isAttacking)
        {
            _animator?.SetBool(_nameAttackAnimator, true);
            _isAttacking = false;
        }
        else
        {
            _animator?.SetBool(_nameAttackAnimator, false);
        }
    }

    void TrySpawn()
    {
        OnTrySpawn?.Invoke();
        if ((_useInputController && _wantToAttack == false) || _clock.IsFinish() == false)
        {
            return;
        }
        SpawnObject();
    }

    void OnDestroy()
    {

    }

    void SpawnObject()
    {
        GameObject gameObject = null;
        if (_transformOffsetPosScale != null)
        {
            if (_transformOffsetRot)
            {
                gameObject = Create(_prefabObject, _objectParentReceptor, _transformOffsetPosScale.position, _transformOffsetRot.rotation, _transformOffsetPosScale.localScale);
            }
            else if(_useForwardToOffsetRot)
            {
                gameObject = Create(_prefabObject, _objectParentReceptor, _transformOffsetPosScale.position, _transformOffsetRot.forward, _transformOffsetPosScale.localScale);
            }
            else
            {
                gameObject = Create(_prefabObject, _objectParentReceptor, _transformOffsetPosScale.position, _transformOffsetPosScale.localScale);
            }
        }
        else
        {
            gameObject = Create(_prefabObject, _objectParentReceptor);
        }

        SetParamTornado(gameObject);

         _isAttacking = true;
        OnSpawn?.Invoke();
        OnSpawnObject?.Invoke(gameObject);
        _onAttackEvent?.Invoke();

        _clock.ResetClock();
    }

    void SetParamTornado(GameObject gameObject)
    {
        Move move = gameObject.GetComponentInChildren<Move>();
        if (move != null)
        {
            move.Velocity = _speedObject;
        }

        AttackMeleeComponent attackMeleeComponent = gameObject.GetComponentInChildren<AttackMeleeComponent>();
        if (attackMeleeComponent != null)
        {
            attackMeleeComponent.Damage = _damageObject;
            attackMeleeComponent.Clock.TimeClock = _attackSpeed;
        }
    }
}
