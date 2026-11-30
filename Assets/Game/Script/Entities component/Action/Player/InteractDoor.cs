using UnityEngine;
using UnityEngine.Events;

public class InteractDoor : Interact
{
    [Header("Event Feedback")]
    [SerializeField] UnityEvent _onOpenEvent;

    void Reset()
    {

    }

    override protected void Awake()
    {
        base.Awake();
    }

    override protected void Start()
    {
        base.Start();
    }

    override protected void Interaction(Animator animator)
    {
        //Debug.Log("Door interaction");
        animator.SetBool(_nameActiveAnimator, true);
        _onOpenEvent?.Invoke();
    }
}
