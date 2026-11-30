using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.Events;
using static PhysicsProxy;
using static SearchComponent;
using System.Collections.Generic;

public class AttackMeleeComponent : MonoBehaviour
{
    TagAll _tagAll;
    bool _wantToAttack;
    bool _isAttacking = false;

    [Header("Config")]
    [SerializeField] int _damage;
    [SerializeField] AdvanceProxy _advanceProxy;

    [Header("Player config")]
    [SerializeField] bool _useInputController;
    
    [Header("Combo (joueur)")]
    [SerializeField] bool _useSwingWindow;

    bool _swingActive;                                    
    readonly HashSet<GameObject> _hitThisSwing = new();   
    
    public bool IsHeavy { get; set; }
    
    public void BeginSwing()
    {
        _hitThisSwing.Clear();
        _swingActive = true;
    }
    
    public void EndSwing()
    {
        _swingActive = false;
    }

    [Header("Component Required")]
    [SerializeField] Clock _clock;
    [SerializeField] PhysicsProxy _physicsProxy;

    [Header("Component Optionnal")]
    private bool HasIAController => _useInputController == false;
    [SerializeField, EnableIf(nameof(HasIAController))] Animator _animator;
    private bool HasAnimator => _animator != null;
    [SerializeField, EnableIf(nameof(HasAnimator))] string _nameAttackAnimator;

    [SerializeField] UnityEvent _onAttackEvent;

    public Action OnTryAttack;
    public Action OnAttack;


    [Header("Show Component")]
    [ShowNativeProperty] TagAll TagAll
    {
        get
        {
            if (_tagAll)
            {
                return _tagAll;
            }

            _tagAll = SearchWithParentRigidbody<TagAll>(gameObject);
            if (_tagAll)
            {
                return _tagAll;
            }
            Debug.LogWarning("AttackMeleeComponent try to search this TagAll, The parentObject must to have Rigidbody and child of Rigidbody must to have TagAll. View SearchComponent.SearchWithRigidbody<TagAll>(gameObject) to view more information");
            return null;
        }
    }

    public bool WantToAttack
    {
        get => _wantToAttack; 
        set => _wantToAttack = value;
    }
    public int Damage
    {
        get => _damage;
        set => _damage = value;
    }
    public Clock Clock
    {
        get => _clock;
        set => _clock = value;
    }

    void Reset()
    {
        _damage = 1;
        _clock = GetComponent<Clock>();
        _animator = GetComponent<Animator>();
        _physicsProxy = GetComponent<PhysicsProxy>();

        _nameAttackAnimator = "Is Attacking";
    }

    void Awake()
    {
        _wantToAttack = false;
        if (_animator == null) _animator = null;

        if (_nameAttackAnimator.Length < 2) _nameAttackAnimator = "";

        
    }

    void Start()
    {
        SetupPhysicProxy();
    }
    void Update()
    {
        UpdateAnimation();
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

    void OnDestroy()
    {

    }

    void SetupPhysicProxy()
    {
        if (_physicsProxy.UseAdvance)
        {
            _advanceProxy.UseStay = true;
            _advanceProxy.UseRigidbody = true;
            _advanceProxy.FuncObjectWithRigidbody += TryAttack;
            _physicsProxy.AddAdvanceFunc(_advanceProxy);
        }
        else
        {
            Debug.LogWarning("The Physic Proxy not use Advance Param");
        }
    }
    
    public void TryAttack(GameObject other)
    {
        OnTryAttack?.Invoke();
        if (_useSwingWindow)
        {
            if (!_swingActive || _hitThisSwing.Contains(other)) return;
        }
        else if ((_useInputController && _wantToAttack == false) || _clock.IsFinish() == false)
        {
            return;
        }
        TagAll tag_other;
        switch (TagAll.MyTag)
        {
            case Tag.Player:
                tag_other = SearchWithParentRigidbody<TagAll>(other);
                if (tag_other == null)
                {
                    return;
                }
                switch (tag_other.MyTag)
                {
                    case Tag.Player:
                        //None
                        break;
                    case Tag.Allie:
                        //None
                        break;
                    case Tag.Enemy:
                        Attack(other);
                        break;
                    case Tag.Boss:
                        Attack(other);
                        break;
                    case Tag.None:
                    case Tag.Count:
                        //None
                        break;
                }
                break;
            case Tag.Allie:
                tag_other = SearchWithParentRigidbody<TagAll>(other);
                if (tag_other == null)
                {
                    return;
                }
                switch (tag_other.MyTag)
                {
                    case Tag.Player:
                        //None
                        break;
                    case Tag.Allie:
                        //None
                        break;
                    case Tag.Enemy:
                        Attack(other);
                        break;
                    case Tag.Boss:
                        Attack(other);
                        break;
                    case Tag.None:
                    case Tag.Count:
                        //None
                        break;
                }
                break;
            case Tag.Enemy:
                tag_other = SearchWithParentRigidbody<TagAll>(other);
                if (tag_other == null)
                {
                    return;
                }
                switch (tag_other.MyTag)
                {
                    case Tag.Player:
                        Attack(other);
                        break;
                    case Tag.Allie:
                        Attack(other);
                        break;
                    case Tag.Enemy:
                        //None
                        break;
                    case Tag.Boss:
                        //None
                        break;
                    case Tag.None:
                    case Tag.Count:
                        //None
                        break;
                }
                break;
            case Tag.Boss:
                tag_other = SearchWithParentRigidbody<TagAll>(other);
                if (tag_other == null)
                {
                    return;
                }
                switch (tag_other.MyTag)
                {
                    case Tag.Player:
                        Attack(other);
                        break;
                    case Tag.Allie:
                        Attack(other);
                        break;
                    case Tag.Enemy:
                        //None
                        break;
                    case Tag.Boss:
                        //None
                        break;
                    case Tag.None:
                    case Tag.Count:
                        //None
                        break;
                }
                break;
            case Tag.None:
            case Tag.Count:
                //None
                break;
        }
    }

    void Attack(GameObject other)
    {
        LifeComponent component = other.GetComponentInChildren<LifeComponent>();
        if (component != null)
        {
            Vector3 direction = other.transform.position - transform.position;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;
            
            Vector3 hitPoint = other.transform.position + Vector3.up;
            foreach (Collider c in other.GetComponentsInChildren<Collider>())
            {
                if (c.isTrigger) continue;
                hitPoint = c.ClosestPoint(transform.position + Vector3.up);
                break;
            }
            
            component.CustomDamage(new HitInfo(_damage, hitPoint, direction, IsHeavy, gameObject));
            
            if (_useSwingWindow) _hitThisSwing.Add(other);

            _isAttacking = true;
            OnAttack?.Invoke();
            _onAttackEvent?.Invoke();
        }
        _clock.ResetClock();
    }
}
