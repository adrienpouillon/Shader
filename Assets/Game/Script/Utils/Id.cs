using NaughtyAttributes;
using System;
using UnityEngine;

public class Id : MonoBehaviour
{
    [SerializeField, ReadOnly] Int64 _id;
    void Awake()
    {
        _id = 0;
    }

    public Int64 GetNewID()
    {
        _id++;
        if(_id == Int64.MaxValue)
        {
            _id = Int64.MinValue;
        }
        return _id;
    }

    public Int64 GetID()
    {
        return _id;
    }
}
