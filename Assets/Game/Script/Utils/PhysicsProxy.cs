using System;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsProxy : MonoBehaviour
{
    [Serializable] public class AdvanceProxy
    {
        public string _debugName;
        public bool _useTrigger;
        public bool _useCollider;
        protected bool _useEnter;
        protected bool _useStay;
        protected bool _useExit;

        protected bool _useAnimator;
        protected Action<Animator> _funcAnimator;

        protected bool _useRigidbody;
        protected Action<GameObject> _funcObjectWithRigidbody;

        protected bool _useGameObject;
        protected Action<GameObject> _funcObjectWithGameObject;

        public bool UseEnter
        {
            get => _useEnter;
            set => _useEnter = value;
        }

        public bool UseStay
        {
            get => _useStay;
            set => _useStay = value;
        }

        public bool UseExit
        {
            get => _useExit;
            set => _useExit = value;
        }

        public bool UseAnimator
        {
            get => _useAnimator;
            set => _useAnimator = value;
        }

        public bool UseRigidbody
        {
            get => _useRigidbody;
            set => _useRigidbody = value;
        }

        public bool UseGameObject
        {
            get => _useGameObject;
            set => _useGameObject = value;
        }

        public Action<Animator> FuncAnimator
        {
            get => _funcAnimator;
            set => _funcAnimator = value;
        }

        public Action<GameObject> FuncObjectWithRigidbody
        {
            get => _funcObjectWithRigidbody;
            set => _funcObjectWithRigidbody = value;
        }

        public Action<GameObject> FuncObjectWithGameObject
        {
            get => _funcObjectWithGameObject;
            set => _funcObjectWithGameObject = value;
        }

        public void SetUse(bool physicsProxyUseTrigger, bool physicsProxyUseCollider)
        {
            _useTrigger = physicsProxyUseTrigger;
            _useCollider = physicsProxyUseCollider;
        }

        public void SetEnterStayExit(bool useEnter, bool useStay, bool useExit)
        {
            _useEnter = useEnter;
            _useStay = useStay;
            _useExit = useExit;
        }

        public void SetAnimator(bool useAnimator, Action<Animator> funcAnimatorLauncher)
        {
            _useAnimator = useAnimator;
            _funcAnimator = funcAnimatorLauncher;
        }

        public void SetRigidBody(bool useRigidbody, Action<GameObject> funcObjectWithRigidbody)
        {
            _useRigidbody = useRigidbody;
            _funcObjectWithRigidbody = funcObjectWithRigidbody;
        }

        public void SetGameObject(bool useGameObject, Action<GameObject> funcObjectWithGameObject)
        {
            _useGameObject = useGameObject;
            _funcObjectWithGameObject = funcObjectWithGameObject;
        }

        public void SetAll(bool physicsProxyUseTrigger, bool physicsProxyUseCollider, bool useEnter, bool useStay,
            bool useEnd, bool useAnimator, Action<Animator> funcAnimatorLauncher, bool useRigidbody,
            Action<GameObject> funcObjectWithRigidbody, bool useGameObject, Action<GameObject> funcObjectWithGameObject)
        {
            _useTrigger = physicsProxyUseTrigger;
            _useCollider = physicsProxyUseCollider;

            _useEnter = useEnter;
            _useStay = useStay;
            _useExit = useEnd;

            _useAnimator = useAnimator;
            _funcAnimator = funcAnimatorLauncher;

            _useRigidbody = useRigidbody;
            _funcObjectWithRigidbody = funcObjectWithRigidbody;

            _useGameObject = useGameObject;
            _funcObjectWithGameObject = funcObjectWithGameObject;
        }
    }

    [Header("Config")] [SerializeField] bool _useDebug;

    [Header("Advance")] [SerializeField] bool _useAdvance;
    List<AdvanceProxy> _listAdvanceFunc;
    bool _useAdvanceEnter;
    bool _useAdvanceStay;
    bool _useAdvanceExit;

    public bool UseAdvance => _useAdvance;
    public List<AdvanceProxy> ListAdvanceFunc => _listAdvanceFunc;
    public bool UseAdvanceEnter => _useAdvanceEnter;
    public bool UseAdvanceStay => _useAdvanceStay;
    public bool UseAdvanceExit => _useAdvanceExit;

    void Reset()
    {
        _useDebug = false;
        _useAdvance = false;
        _useAdvanceEnter = false;
        _useAdvanceStay = false;
        _useAdvanceExit = false;
    }

    void Awake()
    {
        _listAdvanceFunc = new List<AdvanceProxy>();
    }

    void OnDestroy()
    {
        if (_useAdvance)
        {
            if (_useAdvanceEnter)
            {
                _useAdvanceEnter = false;
                onTriggerEnter -= TriggerLauncher;
                onCollisionEnter -= ColliderLauncher;
            }

            if (_useAdvanceStay)
            {
                _useAdvanceStay = false;
                onTriggerStay -= TriggerLauncher;
                onCollisionStay -= ColliderLauncher;
            }

            if (_useAdvanceExit)
            {
                _useAdvanceExit = false;
                onTriggerExit -= TriggerLauncher;
                onCollisionExit -= ColliderLauncher;
            }
        }
    }

    //================== Trigger ===========================

    public event Action<Collider> onTriggerEnter;
    public event Action<Collider> onTriggerStay;
    public event Action<Collider> onTriggerExit;

    void OnTriggerEnter(Collider other)
    {
        if (_useDebug)
        {
            Debug.Log("Trigger Enter");
        }

        onTriggerEnter?.Invoke(other);
    }

    void OnTriggerStay(Collider collision)
    {
        if (_useDebug)
        {
            Debug.Log("Trigger Stay");
        }

        onTriggerStay?.Invoke(collision);
    }

    void OnTriggerExit(Collider collision)
    {
        if (_useDebug)
        {
            Debug.Log("Trigger Exit");
        }

        onTriggerExit?.Invoke(collision);
    }

    //================== Collision ===========================

    public event Action<Collision> onCollisionEnter;
    public event Action<Collision> onCollisionStay;
    public event Action<Collision> onCollisionExit;

    void OnCollisionEnter(Collision collision)
    {
        if (_useDebug)
        {
            Debug.Log("collison Enter");
        }

        onCollisionEnter?.Invoke(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        if (_useDebug)
        {
            Debug.Log("collison Stay");
        }

        onCollisionStay?.Invoke(collision);
    }

    void OnCollisionExit(Collision collision)
    {
        if (_useDebug)
        {
            Debug.Log("collison Exit");
        }

        onCollisionExit?.Invoke(collision);
    }

    //================== Advance ===========================
    public void AddAdvanceFunc(AdvanceProxy advanceParam)
    {
        if (_useDebug)
        {
            Debug.Log("AddAdvanceFunc and add " + advanceParam._debugName);
        }

        if (_useAdvance)
        {
            _listAdvanceFunc.Add(advanceParam);
            if (advanceParam._useTrigger)
            {
                if (_useAdvanceEnter == false && advanceParam.UseEnter)
                {
                    if (_useDebug)
                    {
                        Debug.Log("AddAdvanceFunc enter");
                    }

                    _useAdvanceEnter = true;
                    onTriggerEnter += TriggerLauncher;
                }

                if (_useAdvanceStay == false && advanceParam.UseStay)
                {
                    if (_useDebug)
                    {
                        Debug.Log("AddAdvanceFunc stay");
                    }

                    _useAdvanceStay = true;
                    onTriggerStay += TriggerLauncher;
                }

                if (_useAdvanceExit == false && advanceParam.UseExit)
                {
                    if (_useDebug)
                    {
                        Debug.Log("AddAdvanceFunc exit");
                    }

                    _useAdvanceExit = true;
                    onTriggerExit += TriggerLauncher;
                }
            }

            if (advanceParam._useCollider)
            {
                if (_useAdvanceEnter == false && advanceParam.UseEnter)
                {
                    _useAdvanceEnter = true;
                    onCollisionEnter += ColliderLauncher;
                }

                if (_useAdvanceStay == false && advanceParam.UseStay)
                {
                    _useAdvanceStay = true;
                    onCollisionStay += ColliderLauncher;
                }

                if (_useAdvanceExit == false && advanceParam.UseExit)
                {
                    _useAdvanceExit = true;
                    onCollisionExit += ColliderLauncher;
                }
            }
        }
        else
        {
            Debug.LogWarning("The Advance Param of " + gameObject + " is false but you try add AdvanceProxy");
        }
    }

    //public void DestroyAdvanceFunc(AdvanceProxy advanceParam)
    //{

    //}

    protected virtual void ColliderLauncher(Collision other)
    {
        if (_useDebug)
        {
            Debug.Log("Collider !");
        }

        TriggerLauncher(other.collider);
    }

    protected virtual void TriggerLauncher(Collider other)
    {
        if (_useDebug)
        {
            Debug.Log("Trigger ! (or collider)");
        }

        foreach (AdvanceProxy advanceFunc in _listAdvanceFunc)
        {
            AdvanceFuncLauncher(other, advanceFunc);
        }
    }

    protected virtual void AdvanceFuncLauncher(Collider other, AdvanceProxy advanceFunc)
    {
        bool advanceIsUse = false;

        if (advanceFunc.UseAnimator)
        {
            if (_useDebug)
            {
                Debug.Log("Animator use");
            }

            AnimatorLauncher(other, advanceFunc.FuncAnimator);
            advanceIsUse = true;
        }

        if (advanceFunc.UseRigidbody)
        {
            if (other.attachedRigidbody != null)
            {
                if (_useDebug)
                {
                    Debug.Log("Rigidbody use");
                }

                RigidbodyLauncher(other, advanceFunc.FuncObjectWithRigidbody);
                advanceIsUse = true;
            }
        }

        if (advanceFunc.UseGameObject)
        {
            if (_useDebug)
            {
                Debug.Log("GameObject use");
            }

            GameObjectLauncher(other, advanceFunc.FuncObjectWithGameObject);
            advanceIsUse = true;
        }

        if (_useDebug && advanceIsUse == false)
        {
            Debug.LogWarning("the Advance Param name '" + advanceFunc._debugName + "' of " + gameObject + " have collide with " + other + " is not use in " + advanceFunc + " : useAnimator = " + advanceFunc.UseAnimator + " or (_useRigidbody = " + advanceFunc.UseRigidbody + " and AttachedRigidbody == " + other.attachedRigidbody + ") or useGameObject = " + advanceFunc.UseGameObject);
        }
    }

    protected virtual void AnimatorLauncher(Collider other, Action<Animator> funcAnimatorLauncher)
    {
        GameObject gameObject = other.gameObject;
        Animator animator = gameObject.GetComponentInParent<Animator>();
        if (animator == null)
        {
            return;
        }
        funcAnimatorLauncher(animator);
    }

    protected virtual void RigidbodyLauncher(Collider other, Action<GameObject> funcObjectWithRigidbody)
    {
        Rigidbody rigidbody = other.attachedRigidbody;
        if (rigidbody == null)
        {
            return;
        }
        funcObjectWithRigidbody(rigidbody.gameObject);
    }

    protected virtual void GameObjectLauncher(Collider other, Action<GameObject> funcObjectWithGameObject)
    {
        GameObject gameObject = other.gameObject;
        funcObjectWithGameObject(gameObject);
    }

    public void AnimatorLaunch(Collider other, Action<Animator> funcAnimatorLauncher)
    {
        AnimatorLauncher(other, funcAnimatorLauncher);
    }

    public void RigidbodyLaunch(Collider other, Action<GameObject> funcObjectWithRigidbody)
    {
        RigidbodyLauncher(other, funcObjectWithRigidbody);
    }

    public void GameObjectLaunch(Collider other, Action<GameObject> funcObjectWithGameObject)
    {
        RigidbodyLauncher(other, funcObjectWithGameObject);
    }
}
