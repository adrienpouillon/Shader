using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static PhysicsProxy;
public class Climbing : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] AdvanceProxy _advanceProxy;

    [Header("Component Required")]
    [SerializeField] Transform _target;
    [SerializeField] Rigidbody _rb;
    [SerializeField] PhysicsProxy _physicsProxy;


    bool _touchingLadder;

    void Awake()
    {
        _touchingLadder = false;
    }

    void Start()
    {
        SetupPhysicProxy();
    }

    void OnDestroy()
    {
        
    }

    void Update()
    {
        if (_touchingLadder)
        {
            _rb.useGravity = false;
            _rb.AddForce(Vector3.up * 15);
        }
        else
        {
            _rb.useGravity = true;
        }
        _touchingLadder = false;

    }

    void SetupPhysicProxy()
    {
        if (_physicsProxy.UseAdvance)
        {
            _advanceProxy.UseStay = true;
            _advanceProxy.UseRigidbody = true;
            _advanceProxy.FuncObjectWithRigidbody += CheckColliderLadder;
            _physicsProxy.AddAdvanceFunc(_advanceProxy);
        }
        else
        {
            Debug.LogWarning("The Physic Proxy not use Advance Param");
        }
    }

    void CheckColliderLadder(GameObject gameObj)
    {
        TagAll type = gameObj.GetComponentInChildren<TagAll>();
        if (type != null && type.MyTag == Tag.Ladder)
        {
            _touchingLadder = true;
            Debug.Log("Trigger4");
        }

    }
}
