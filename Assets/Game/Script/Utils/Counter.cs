using System;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] float _value;

    public event Action onValueUpdate;
    public event Action onValueAdd;
    public event Action onValueSupp;


    public float valueCount => _value;

    void Awake()
    {
        _value = 0;
    }
    public bool IsEgal(float value)
    {
        return _value < value + 0.01f && _value > value - 0.01f;
    }
    public bool IsMore(float value)
    {
        return _value > value;
    }
    public bool IsLess(float value)
    {
        return _value < value;
    }
    public void Increment()
    {
        _value += 1f;

        onValueUpdate?.Invoke();
        onValueAdd?.Invoke();
        
    }

    public void Desincrement()
    {
        _value -= 1f;

        onValueUpdate?.Invoke();
        onValueSupp?.Invoke();
    }

    public void Increment(float value)
    {
        _value += value;

        onValueUpdate?.Invoke();

        if (value > 0f)
        {
            onValueAdd?.Invoke();
            onValueUpdate?.Invoke();
        }
        else if (value < 0f)
        {
            onValueSupp?.Invoke();
            onValueUpdate?.Invoke();
        }
    }

    public void SetValue(float value)
    {
        _value = value;
    }
    public void Reset()
    {
        _value = 0;
    }
}
