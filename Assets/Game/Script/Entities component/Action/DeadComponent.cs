using NaughtyAttributes;
using System;
using UnityEngine;

public class DeadComponent : MonoBehaviour
{
    [Header("Component Required")]
    [SerializeField] GameObject _parentObject;

    [Header("Component Optional to launch dead")]
    [SerializeField] LifeComponent _currentPvLife;
    [SerializeField] Clock _timeToDeathClock; // is a clock for add LifeTime when timeout the process to dead is launch*

    [Header("Component Optional to delay dead")]
    [SerializeField] Clock _delayToDeadClock; // is a clock to temporise the dead, when timeout the parent is destroy
    private bool HasClockDead => _delayToDeadClock != null;
    [SerializeField, EnableIf(nameof(HasClockDead))] Animator _delayToDeadAnimator;
    private bool HasAnimator => _delayToDeadAnimator != null;
    [SerializeField, EnableIf(nameof(HasAnimator))] string _nameDeadAnimator;

    [Header("Component Optional")]
    [SerializeField] GameObject _desactiveGameobject;




    public Action OnTestDead;
    public Action OnLaunchDead;
    public Action OnDeadFinally;


    void Reset()
    {
        _timeToDeathClock = GetComponent<Clock>();
        _currentPvLife = GetComponent<LifeComponent>();
        _parentObject = GetComponentInParent<Rigidbody>()?.gameObject;

        _nameDeadAnimator = "Is Dead";
    }

    void Start()
    {
        if (_currentPvLife == null) { _currentPvLife = null; }
        else { _currentPvLife.OnDamageLittle += TestLife; }

        if (_timeToDeathClock == null) { _timeToDeathClock = null; }
        else { _timeToDeathClock.OnFinish += LaunchDead; }

        if (_delayToDeadClock == null) { _delayToDeadClock = null; }
        else { OnLaunchDead += ResetClock; }
        
        if (_delayToDeadAnimator == null) { _delayToDeadAnimator = null; }

        if (_desactiveGameobject == null) { _desactiveGameobject = null; }
    }

    void Update()
    {
        OnTestDead?.Invoke();
    }

    void OnDestroy()
    {
        if (_currentPvLife != null) { _currentPvLife.OnDamageLittle -= TestLife; }

        if (_timeToDeathClock != null) { _timeToDeathClock.OnFinish -= LaunchDead; }

        if (_delayToDeadClock != null) 
        { OnLaunchDead -= ResetClock; 
            _delayToDeadClock.OnFinish -= Dead; }
    }

    void TestLife(int i)
    {
        if(_currentPvLife.IsDead())
        {
            LaunchDead();
        }
    }

    public void LaunchDead()
    {
        if(_desactiveGameobject!=null)
        {
            _desactiveGameobject.SetActive(false);
        }

        OnLaunchDead?.Invoke();
        //entity has animation
        if (_delayToDeadClock != null)
        {
            if (_delayToDeadAnimator != null && _nameDeadAnimator != "")
            {
                _delayToDeadAnimator.SetBool(_nameDeadAnimator, true);
            }
        }
        //no animation and instant destroy
        else
        {
            Dead();
        }
    }

    public void Dead()
    {
        OnDeadFinally?.Invoke();
        Destroy(_parentObject);
    }

    void ResetClock()
    {
        _delayToDeadClock.ResetClock();
        _delayToDeadClock.OnFinish += Dead;
        OnLaunchDead -= ResetClock;
    }
}
