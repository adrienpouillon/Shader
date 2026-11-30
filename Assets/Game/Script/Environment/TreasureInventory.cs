using System;
using UnityEngine;
using UnityEngine.Events;

public class TreasureInventory : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] float _targetValue;

    [Header("Component Required")]
    [SerializeField] Counter _counter;
    

    [Header("Event Feedback")]
    [SerializeField] UnityEvent _onTargetReachedEvent;
    public event Action _onTargetReached;

    bool onTargetReached;

    public bool OnTargetReached => onTargetReached;

    public float TargetValue => _targetValue;

    void Start()
    {
        onTargetReached = false;

        _counter.onValueAdd += IsTargetReached;
    }

    void IsTargetReached()
    {
        if(_counter.IsMore(_targetValue-1))
        {
            onTargetReached = true;
            _onTargetReachedEvent?.Invoke();
            _onTargetReached?.Invoke();
        }
    }

    void Reset()
    {
        _targetValue = 0f;
    }

    void OnDestroy()
    {
        _counter.onValueAdd -= IsTargetReached;
    }
}
