using UnityEngine;
using static PhysicsProxy;

public class CollectComponent : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] AdvanceProxy _advanceProxy;
    [SerializeField] public TypeObject _type;

    [Header("Component Required")]
    [SerializeField] Counter _counter;
    [SerializeField] PhysicsProxy _physicsProxy;

    void Awake()
    {
        
    }

    void Start()
    {
        SetupPhysicProxy();
    }

    void SetupPhysicProxy()
    {
        if (_physicsProxy.UseAdvance)
        {
            _advanceProxy.UseStay = true;
            _advanceProxy.UseRigidbody = true;
            _advanceProxy.FuncObjectWithRigidbody += Collect;
            _physicsProxy.AddAdvanceFunc(_advanceProxy);
        }
        else
        {
            Debug.LogWarning("The Physic Proxy not use Advance Param");
        }
    }

    void Collect(GameObject gameObj)
    {
        CollectableType type = gameObj.GetComponentInParent<CollectableType>();
        if (type != null && type.Lock == false && type.type == _type)
        {
            _counter.Increment();
            Destroy(gameObj);
        }
    }

    void OnDestroy()
    {
        
    }
}
