using NaughtyAttributes;
using System;
using UnityEngine;

public class AttackReady : MonoBehaviour
{
    bool isNotLaunchPrev;
    bool isNotLaunchPost;

    [Header("Config")]
    [SerializeField] bool _usePrevAttackEffect;
    [SerializeField] bool _useOnAttackEffect;
    [SerializeField] bool _usePostAttackEffect;
    

    [Header("Prev")]
    [SerializeField, EnableIf(nameof(_usePrevAttackEffect))] Clock _clockPrevAttack;
    [SerializeField, EnableIf(nameof(_usePrevAttackEffect))] float _offsetTimeTriggerPrevAttack;

    [Header("On")]
    [SerializeField, EnableIf(nameof(_useOnAttackEffect))] Clock _clockOnAttack;

    [Header("Post")]
    [SerializeField, EnableIf(nameof(_usePostAttackEffect))] Clock _clockPostAttack;
    [SerializeField, EnableIf(nameof(_usePostAttackEffect))] float _offsetTimeTriggerPostAttack;

    [Header("Component Optional")]
    [SerializeField] bool _useAttackMelee;
    [SerializeField] bool _useAttackRange;
    [SerializeField, EnableIf(nameof(_useAttackMelee))] AttackMeleeComponent _attackMeleeComponent;
    [SerializeField, EnableIf(nameof(_useAttackRange))] AttackRangeComponent _attackRangeComponent;

    public Action OnPrevAttack;
    public Action OnOnAttack;
    public Action OnPostAttack;

    void Reset()
    {
        _usePrevAttackEffect = false;
        _useOnAttackEffect = false;
        _usePostAttackEffect = false;

        _offsetTimeTriggerPrevAttack = 0f;
        _offsetTimeTriggerPostAttack = 0f;
    }

    void Awake()
    {
        if (_clockPrevAttack == null) _clockPrevAttack = null;
        if (_clockOnAttack == null) _clockOnAttack = null;
        if (_clockPostAttack == null) _clockPostAttack = null;

        if (_usePrevAttackEffect)
        {
            if (_useAttackMelee)
            {
                _attackMeleeComponent.OnTryAttack += LaunchResetPrevAttack;
            }
            else if (_useAttackRange)
            {
                _attackRangeComponent.OnTrySpawn += LaunchResetPrevAttack;
            }
            else
            {
                _clockPrevAttack.OnFinish += LaunchResetPrevAttack;
            }
        }
        if (_usePostAttackEffect)
        {
            _clockPostAttack.OnFinish += LaunchResetPostAttack;
        }


        if (_useOnAttackEffect)
        {
            if (_useAttackMelee)
            {
                _attackMeleeComponent.OnAttack += LaunchOnAttack;
            }
            else if (_useAttackRange)
            {
                _attackRangeComponent.OnSpawn += LaunchOnAttack;
            }
            else
            {
                _clockPrevAttack.OnFinish += LaunchOnAttack;
            }
        }

        isNotLaunchPrev = false;
        isNotLaunchPost = false;

        if(_offsetTimeTriggerPrevAttack < 0f)
        {
            Debug.Log("Use AttackReady with _offsetTimeTriggerPrevAttack < 0, so AttackReady use as 'timeTargetPrev = clock - _offsetTimeTriggerPrevAttack'");
        }
        if (_offsetTimeTriggerPostAttack < 0f)
        {
            Debug.Log("Use AttackReady with _offsetTimeTriggerPostAttack < 0, so you can use _usePrevAttackEffect instead of _usePostAttackEffect");
        }
    }

    void Start()
    {
        isNotLaunchPrev = true;
    }

    void Update()
    {
        if(_usePrevAttackEffect)
        {
            float process = _clockPrevAttack.TimeProcess;
            float clock = _clockPrevAttack.TimeClock;
            float timeTarget = clock - _offsetTimeTriggerPrevAttack;

            if (process >= timeTarget && isNotLaunchPrev == false && process < clock)
            {
                LaunchPrevAttack();
                isNotLaunchPrev = true;
            }
        }
        if (_usePostAttackEffect)
        {
            float process = _clockPostAttack.TimeProcess;
            float clock = _clockPostAttack.TimeClock;
            float timeTarget = clock + _offsetTimeTriggerPostAttack;
            float timeTargetReset = _offsetTimeTriggerPostAttack;

            if ((process >= timeTargetReset || process >= timeTarget) && isNotLaunchPost == true)
            {
                LaunchPostAttack();
                isNotLaunchPost = false;
            }
        }
    }

    void LaunchPrevAttack()
    {
        OnPrevAttack?.Invoke();
    }

    void LaunchOnAttack()
    {
        OnOnAttack?.Invoke();
    }

    void LaunchPostAttack()
    {
        OnPostAttack?.Invoke();
    }

    void LaunchResetPrevAttack()
    {
        isNotLaunchPrev = false;
    }

    void LaunchResetPostAttack()
    {
        isNotLaunchPost = true;
    }
}
