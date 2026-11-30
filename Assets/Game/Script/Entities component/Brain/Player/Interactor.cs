using UnityEngine;
using static PhysicsProxy;

public class Interactor : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] AdvanceProxy _advanceProxy;

    [Header("Component Required")]
    [SerializeField] PhysicsProxy _physicsProxy;

    bool _wantToInteract;

    public bool WantToInteract
    {
        get => _wantToInteract;
        set => _wantToInteract = value;
    }

    public PhysicsProxy PhysicsProxy
    {
        get => _physicsProxy;
    }

    public AdvanceProxy AdvanceProxy
    {
        get => _advanceProxy;
        set => _advanceProxy = value;
    }

    void Awake()
    {
        _wantToInteract = false;
    }
}
