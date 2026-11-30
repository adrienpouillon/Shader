using System;
using NaughtyAttributes;
using UnityEngine;

public class ComboAttack : MonoBehaviour
{
    // ---------- Données d'un coup ----------
    [Serializable]
    public class ComboStep
    {
        public string StateName = "Attack_1";
        
        [Range(0f, 1f)] public float ChainWindowStart = 0.35f;
        
        [Range(0f, 1f)] public float ChainWindowEnd = 0.85f;
        
        public int Damage = 1;
        
        public bool IsHeavy = false;
    }

    [Header("Component Required")]
    [SerializeField] Animator _animator;
    [SerializeField] AttackMeleeComponent _melee;

    [Header("Combo")]
    [SerializeField] ComboStep[] _steps =
    {
        new ComboStep { StateName = "Attack_1", Damage = 1 },
        new ComboStep { StateName = "Attack_2", Damage = 1 },
        new ComboStep { StateName = "Attack_3", Damage = 2 },
        new ComboStep { StateName = "Attack_4", Damage = 3, IsHeavy = true },
    };

    [Header("Réglages")]
    [SerializeField, Min(0f)] float _crossFade = 0.08f;
    
    [SerializeField, Min(0f)] float _inputBuffer = 0.25f;
    
    [SerializeField, Min(0f)] float _comboCooldown = 0.3f;
    
    [SerializeField] bool _lockMovement = true;

    [SerializeField] int _animatorLayer = 0;

    // ---------- Événements (pour les effets : traînées, sons...) ----------
    public event Action<int, ComboStep> OnStepStarted;
    public event Action OnComboEnded;

    // ---------- État ----------
    public bool IsAttacking { get; private set; }
    public int CurrentStepIndex { get; private set; } = -1;
    public ComboStep CurrentStep => IsAttacking ? _steps[CurrentStepIndex] : null;
    public bool LockMovement => _lockMovement && IsAttacking;

    [ShowNativeProperty] string Debug_State =>
        IsAttacking ? $"Coup {CurrentStepIndex + 1} / {_steps.Length}" : "Aucune attaque";

    float _lastClickTime = -999f;  
    float _cooldownEndTime;       
    float _stepStartTime;         
    bool _enteredState;           

    void Reset()
    {
        _animator = GetComponentInParent<Animator>();
    }

    // ---------- Appelé par Brain à chaque clic ----------
    public void RequestAttack()
    {
        _lastClickTime = Time.time; 
    }

    bool HasBufferedClick => Time.time - _lastClickTime <= _inputBuffer;

    void Update()
    {
        if (!IsAttacking)
        {
            if (HasBufferedClick && Time.time >= _cooldownEndTime)
                StartStep(0);
            return;
        }

        UpdateCurrentStep();
    }

    void UpdateCurrentStep()
    {
        ComboStep step = _steps[CurrentStepIndex];
        AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(_animatorLayer);
        bool inOurState = state.IsName(step.StateName);

        if (inOurState)
        {
            _enteredState = true;
        }
        else if (_enteredState && !_animator.IsInTransition(_animatorLayer))
        {
            EndCombo();
            return;
        }
        else if (!_enteredState && Time.time - _stepStartTime > 1f)
        {
            Debug.LogWarning($"ComboAttack : l'état '{step.StateName}' n'a pas été trouvé dans l'Animator.", this);
            EndCombo();
            return;
        }

        if (!inOurState) return; 

        float t = state.normalizedTime;
        bool isLastStep = CurrentStepIndex >= _steps.Length - 1;
        bool inWindow = t >= step.ChainWindowStart && t <= step.ChainWindowEnd;

        if (!isLastStep && inWindow && HasBufferedClick)
            StartStep(CurrentStepIndex + 1);
    }

    void StartStep(int index)
    {
        ComboStep step = _steps[index];

        CurrentStepIndex = index;
        IsAttacking = true;
        _enteredState = false;
        _stepStartTime = Time.time;
        _lastClickTime = -999f; 
        _animator.CrossFadeInFixedTime(step.StateName, _crossFade, _animatorLayer, 0f);
        
        if (_melee != null)
        {
            _melee.Damage = step.Damage;
            _melee.IsHeavy = step.IsHeavy;
            _melee.BeginSwing();
        }
        
        OnStepStarted?.Invoke(index, step);
    }

    void EndCombo()
    {
        if (_melee != null) _melee.EndSwing();
        
        IsAttacking = false;
        CurrentStepIndex = -1;
        _cooldownEndTime = Time.time + _comboCooldown;
        OnComboEnded?.Invoke();
    }

    [Button("Test : clic")]
    void TestClick() => RequestAttack();
}