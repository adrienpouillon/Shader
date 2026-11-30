using UnityEngine;

public class Interact : MonoBehaviour
{
    [Header("Config Parent")]
    [SerializeField] protected string _nameActiveAnimator;

    [Header("Component Required Parent")]
    [SerializeField] public Interactor _interactor;

    virtual protected void Awake()
    {
        
    }

    virtual protected void Start()
    {
        SetupPhysicProxy();
    }

    virtual protected void OnDestroy()
    {
        
    }

    virtual protected void SetupPhysicProxy()
    {
        if (_interactor.PhysicsProxy.UseAdvance)
        {
            _interactor.AdvanceProxy.UseStay = true;
            _interactor.AdvanceProxy.UseAnimator = true;
            _interactor.AdvanceProxy.FuncAnimator += InteractionLauncher;
            _interactor.PhysicsProxy.AddAdvanceFunc(_interactor.AdvanceProxy);
        }
        else
        {
            Debug.LogWarning("The Physic Proxy not use Advance Param");
        }
    }

    void InteractionLauncher(Animator animator)
    {
        if (_interactor.WantToInteract)
        {
            Interaction(animator);
        }
    }
            

    virtual protected void Interaction(Animator animator)
    {
        Debug.Log("In");
    }

}
