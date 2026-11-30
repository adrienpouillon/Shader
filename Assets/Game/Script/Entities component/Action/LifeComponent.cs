using System;
using UnityEngine;
using NaughtyAttributes;

public class LifeComponent : MonoBehaviour
{
    [Header("Config PV")]
    [SerializeField] int _startPv;
    [SerializeField] int _maxPv;
    [SerializeField] int _minPv;
    [SerializeField, ReadOnly] int _pv;

    [Header("Component Required")]
    [SerializeField] GameObject _parentObject;

    [Header("Config Action")]
    [SerializeField] int _health;
    [SerializeField] int _damage;

    [Header("Component Optionnal")]
    [SerializeField] Animator _animator;
    private bool HasAnimator => _animator != null;
    [SerializeField, EnableIf(nameof(HasAnimator))] Clock _clockHit;
    [SerializeField, EnableIf(nameof(HasAnimator))] Clock _clockHealth;

    [SerializeField] string _nameDamageAnimator;
    [SerializeField] string _nameHealthAnimator;

    public event Action<int> OnUpdateLife;
    public event Action<int> OnHealthAll;
    public event Action<int> OnHealthLittle;
    public event Action<int> OnDamageAll;
    public event Action<int> OnDamageLittle;
    public event Action<HitInfo> OnHit;


    public int CurrentPV
    {
        get { return _pv; }

        set
        {
            int formerPV = _pv;
            if (IsDead())
            {
                Debug.LogError("PV ne peut pas �tre en dessous de 0");
            }
            _pv = value;

            if(formerPV < _pv)
            {
                OnDamageLittle?.Invoke(_pv);
            }
            else if (formerPV > _pv)
            {
                OnHealthLittle?.Invoke(_pv);
            }
            OnUpdateLife?.Invoke(_pv);
        }
    }
    public int MaxPV
    {
        get { return _maxPv; }
    }
    public int MinPV
    {
        get { return _minPv; }
    }

    void Reset()
    {
        _startPv = 100;
        _maxPv = 100;
        _minPv = 0;

        _damage = 1;
        _health = 1;
        
        _clockHit = GetComponent<Clock>();
        _clockHealth = GetComponent<Clock>();

        _animator = GetComponent<Animator>();
        _nameDamageAnimator = "Is Hiting";
        _nameHealthAnimator = "Is Heathing";
    }

    void Awake()
    {
        AllHealth();

        if (_animator == null) _animator = null;
    }

    void Start()
    {
        
    }

    void Update()
    {
        //Stop hit animation
        if (_clockHit != null && _clockHit.IsFinish())
        {
            SetAnimation(_nameDamageAnimator, false);
        }

        //Stop Health animation
        if (_clockHealth != null && _clockHealth.IsFinish())
        {
            SetAnimation(_nameHealthAnimator, false);
        }

    }

    //Health function

    public void AllHealth()
    {
        _pv += _startPv;
        if (_pv > _maxPv)
        {
            _pv = _maxPv;
        }
        OnUpdateLife?.Invoke(_pv);
        OnHealthAll?.Invoke(_pv);
        SetAnimation(_nameHealthAnimator, true);
        _clockHealth?.ResetClock();
    }

    public void DefaultHealth()
    {
        _pv += _health;
        if (_pv > _maxPv)
        {
            _pv = _maxPv;
        }
        OnUpdateLife?.Invoke(_pv);
        OnHealthLittle?.Invoke(_pv);
        SetAnimation(_nameHealthAnimator, true);
        _clockHealth?.ResetClock();
    }

    public void CustomHealth(int health)
    {
        _pv += health;
        if (_pv > _maxPv)
        {
            _pv = _maxPv;
        }
        OnUpdateLife?.Invoke(_pv);
        OnHealthLittle?.Invoke(_pv);
        SetAnimation(_nameHealthAnimator, true);
        _clockHealth.ResetClock();
    }

    //dammage function
    public void DefaultDamageAll()
    {
        _pv -= _minPv;
        OnUpdateLife?.Invoke(_pv);
        OnDamageAll?.Invoke(_pv);
        SetAnimation(_nameDamageAnimator, true);
        _clockHit.ResetClock();
    }
    public void DefaultDamage()
    {
        _pv -= _damage;
        OnUpdateLife?.Invoke(_pv);
        OnDamageLittle?.Invoke(_pv);
        SetAnimation(_nameDamageAnimator, true);
        _clockHit.ResetClock();
        
    }

    public void CustomDamage(int damage)
    {
        Vector3 center = (_parentObject != null ? _parentObject.transform.position : transform.position) + Vector3.up;
        CustomDamage(new HitInfo(damage, center, Vector3.zero, false, null));
    }
    
    public void CustomDamage(HitInfo hit)
    {
        _pv -= hit.Damage;
        OnUpdateLife?.Invoke(_pv);
        OnDamageLittle?.Invoke(_pv);
        SetAnimation(_nameDamageAnimator, true);
        _clockHit.ResetClock();

        OnHit?.Invoke(hit); 
    }

    //other function
    public bool IsDead()
    {
        if (_pv <= _minPv)
        { 
            return true;
        }
        return false;
    }

    void SetAnimation(string nameBool, bool boolean)
    {
        if (nameBool != "")
        {
            _animator?.SetBool(nameBool, boolean);
        }
    }
}

