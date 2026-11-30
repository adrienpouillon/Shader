using UnityEngine;
using System;

[Serializable] public enum TypeObject
{
    expCoin,
    rankCoin,
    ecuCoin,
    artefact,
    treasure
}

public class CollectableType : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] TypeObject _typePiece;
    [SerializeField] int _quantity;
    [SerializeField] bool _lock;

    [Header("Component Optionnal")]
    [SerializeField] Clock _clock;

    public TypeObject type => _typePiece;
    public bool Lock
    {
        get { return _lock;}
        set 
        {
            if (_clock != null)
            {
                if (value)
                {
                    _clock.ResetClock();
                    _clock.OnFinish += SetLockTrue;
                }
                else
                {
                    _clock.ResetClock();
                    _clock.OnFinish += SetLockfalse;
                }
            }
            else
            {
                _lock = value;
            }
        }
    }

    public int Value => _quantity;

    void Reset()
    {
        _quantity = 1;
        _lock = false;
    }

    void Awake()
    {
        if (_clock == null)
        {
            _clock = null;
        }
    }

    void SetLockTrue()
    {
        _lock = true;
        _clock.OnFinish -= SetLockTrue;
    }

    void SetLockfalse()
    {
        _lock = false;
        _clock.OnFinish -= SetLockfalse;
    }

}
