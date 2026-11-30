using UnityEngine;
using System;
using static SearchComponent;

public class DeadTornado : MonoBehaviour
{
    [Header("Component Required")]
    [SerializeField] Move _moveToDead;
    [SerializeField] PhysicsProxy _colliderToDeadPhysicsProxy;
    [SerializeField] TransformEffect _timerToDeadTransformEffect;
    [SerializeField] DeadComponent _deadComponent;
    [SerializeField] TransformEffect _destroyTransformEffect;

    public Action _onStundAndDestroy;

    void Reset()
    {
        _moveToDead = SearchWithParentRigidbody<Move>(gameObject);
        _colliderToDeadPhysicsProxy = SearchWithParentRigidbody<PhysicsProxy>(gameObject);
        _timerToDeadTransformEffect = GetComponent<TransformEffect>();

        _deadComponent = GetComponent<DeadComponent>();
        
        _destroyTransformEffect = GetComponent<TransformEffect>();
    }

    void Start()
    {
        _timerToDeadTransformEffect.OnFinish += _deadComponent.Dead;

        _deadComponent.OnLaunchDead += _destroyTransformEffect.SetStart;

        _colliderToDeadPhysicsProxy.onTriggerEnter += IsTouch;
        _onStundAndDestroy += _destroyTransformEffect.SetStop;
        _onStundAndDestroy += _timerToDeadTransformEffect.SetStop;
    }

    void OnDestroy()
    {
        _timerToDeadTransformEffect.OnFinish -= _deadComponent.LaunchDead;

        _deadComponent.OnLaunchDead -= _destroyTransformEffect.SetStart;

        _colliderToDeadPhysicsProxy.onTriggerEnter -= IsTouch;
        _onStundAndDestroy -= _destroyTransformEffect.SetStop;
        _onStundAndDestroy -= _timerToDeadTransformEffect.SetStop;
    }

    void IsTouch(Collider other)
    {
        _colliderToDeadPhysicsProxy.RigidbodyLaunch(other, StundAndDestroy);
    }

    void StundAndDestroy(GameObject my)
    {
        TagAll tag = my.GetComponentInChildren<TagAll>();
        if (tag != null && tag.MyTag != Tag.Player)
        {
            _onStundAndDestroy?.Invoke();
            _moveToDead.Velocity = new Vector3(0f, 0f, 0f);
            _deadComponent.LaunchDead();
        }
    }
}
