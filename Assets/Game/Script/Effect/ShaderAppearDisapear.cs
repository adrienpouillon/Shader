using NaughtyAttributes;
using System;
using UnityEngine;
using static SearchComponent;

public class ShaderAppearDisapear : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] VFXIDSO _idVFX;

    [Header("Config Value & Type")]
    [SerializeField] bool _useFloat;
    [SerializeField, EnableIf(nameof(_useFloat))] float _valueToDisableF;
    [SerializeField, EnableIf(nameof(_useFloat))] float _valueToEnableF;

    [SerializeField] bool _useVector2;
    [SerializeField, EnableIf(nameof(_useVector2))] Vector2 _valueToDisableV2;
    [SerializeField, EnableIf(nameof(_useVector2))] Vector2 _valueToEnableV2;

    [SerializeField] bool _useVector3;
    [SerializeField, EnableIf(nameof(_useVector3))] Vector3 _valueToDisableV3;
    [SerializeField, EnableIf(nameof(_useVector3))] Vector3 _valueToEnableV3;

    [SerializeField] bool _useVector4;
    [SerializeField, EnableIf(nameof(_useVector4))] Vector4 _valueToDisableV4;
    [SerializeField, EnableIf(nameof(_useVector4))] Vector4 _valueToEnableV4;

    [Header("Config Timing & Func")]
    [SerializeField] bool _useInPrevTiming;
    [SerializeField] bool _useInOnTiming;
    [SerializeField] bool _useInPostTiming;

    [SerializeField] bool _useAppear;
    [SerializeField] bool _useAppearDisappear;
    [SerializeField] bool _useDisappearAppear;
    [SerializeField] bool _useDisappear;


    [Header("Config Other")]
    [SerializeField] float _durationToEnable;
    [SerializeField] float _durationToDisable;

    [SerializeField] bool _canEnableOnStart;
    [SerializeField] bool _canDisableOnStart;

    [Header("Component Required")]
    [SerializeField] AttackReady _attackEvent;
    [SerializeField] ShaderLauncher _vFXLauncher;

    void Reset()
    {
        _useVector3 = true;
        _valueToDisableV3 = new Vector3(0f, 0f, 0f);
        _valueToEnableV3 = new Vector3(0f, 0f, 1f);

        _useInPrevTiming = true;
        _useAppearDisappear = true;

        _durationToEnable = 1f;
        _durationToDisable = 1f;

        _attackEvent = GetComponent<AttackReady>();
        _vFXLauncher = SearchWithParentRigidbody<ShaderLauncher>(gameObject);
    }


    void Start()
    {
        int oneChoose = Convert.ToInt32(_useFloat) + Convert.ToInt32(_useVector2) + Convert.ToInt32(_useVector3) + Convert.ToInt32(_useVector4);
        switch(oneChoose)
        {
            case 0:
                Debug.LogWarning("Use ShaderAppearDisapear with any value use, you must choose 1 beteween _useFloat, _useVector2, _useVector3 or _useVector4");
                break;
            case 2:
            case 3:
            case 4:
                Debug.LogWarning("Use ShaderAppearDisapear with too many value use, you must choose only 1 beteween _useFloat, _useVector2, _useVector3 or _useVector4");
                break;
        }

        if(_useInPrevTiming)
        {
            _attackEvent.OnPrevAttack += LaunchFunc;
        }

        if (_useInOnTiming)
        {
            _attackEvent.OnOnAttack += LaunchFunc;
        }

        if (_useInPostTiming)
        {
            _attackEvent.OnPostAttack += LaunchFunc;
        }

        if (_canEnableOnStart)
        {
            Appear();
        }

        if (_canDisableOnStart)
        {
            Disappear();
        }
    }

    void LaunchFunc()
    {
        if (_useAppear)
        {
            Appear();
        }
        if (_useAppearDisappear)
        {
            AppearToDisappear();
        }
        if (_useDisappearAppear)
        {
            DisappearToAppear();
        }
        if (_useDisappear)
        {
            Disappear();
        }
    }




    void AppearToDisappear()
    {
        Appear(Disappear);
    }

    void DisappearToAppear()
    {
        Disappear(Appear);
    }

    void Appear(Action nextStep)
    {
        _vFXLauncher.LaunchAsyncLerp(_idVFX, GetDisable(), _durationToEnable, GetEnable(), _vFXLauncher.VoidFunc, nextStep);
    }

    void Disappear(Action nextStep)
    {
        _vFXLauncher.LaunchAsyncLerp(_idVFX, GetEnable(), _durationToDisable, GetDisable(), _vFXLauncher.VoidFunc, nextStep);
    }
    void Appear()
    {
        _vFXLauncher.LaunchAsyncLerp(_idVFX, GetDisable(), _durationToEnable, GetEnable(), _vFXLauncher.VoidFunc, _vFXLauncher.VoidFunc);
    }

    void Disappear()
    {
        _vFXLauncher.LaunchAsyncLerp(_idVFX, GetEnable(), _durationToDisable, GetDisable(), _vFXLauncher.VoidFunc, _vFXLauncher.VoidFunc);
    }

    object GetEnable()
    {
        if (_useFloat)
        {
            return _valueToEnableF;
        }
        if (_useVector2)
        {
            return _valueToEnableV2;
        }
        if (_useVector3)
        {
            return _valueToEnableV3;
        }
        if (_useVector4)
        {
            return _valueToEnableV4;
        }
        return null;
    }

    object GetDisable()
    {
        if (_useFloat)
        {
            return _valueToDisableF;
        }
        if (_useVector2)
        {
            return _valueToDisableV2;
        }
        if (_useVector3)
        {
            return _valueToDisableV3;
        }
        if (_useVector4)
        {
            return _valueToDisableV4;
        }
        return null;
    }

}
