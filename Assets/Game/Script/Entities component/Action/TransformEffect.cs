using NaughtyAttributes;
using System;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Mathf;

public class TransformEffect : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] bool _isStart;

    [SerializeField] bool _useOffset;
    [SerializeField] bool _usePos;
    [SerializeField] bool _useScale;
    [SerializeField, EnableIf(nameof(_usePos))] Vector3 _posGoal;
    [SerializeField, EnableIf(nameof(_useScale))] Vector3 _scaleGoal;
    [SerializeField] float _timeToStart;
    [SerializeField] bool _isRollBackAtEnd;
    [SerializeField] bool _canDeleteThisObject;


    [Header("Component Required")]
    [SerializeField] Transform _transformObject;
    [SerializeField] Clock _durationClock;

    public Action OnStart;
    public Action OnStop;
    public Action OnFinish;

    Vector3 _beginPosGoal;
    Vector3 _endPosGoal;

    Vector3 _beginScaleGoal;
    Vector3 _endScaleGoal;

    public bool IsStart
    {
        get { return _isStart; }
        set
        {
            if(value && _transformObject != null && _durationClock != null)
            {
                _isStart = true;

                if (_useOffset)
                {
                    if (_usePos)
                    {
                        _beginPosGoal = _transformObject.position;
                        _endPosGoal = _transformObject.position + _posGoal;
                    }

                    if (_useScale)
                    {
                        _beginScaleGoal = _transformObject.localScale;
                        _endScaleGoal = _transformObject.localScale + _scaleGoal;
                    }
                }
                else
                {
                    if (_usePos)
                    {
                        _beginPosGoal = _transformObject.position;
                        _endPosGoal = _posGoal;
                    }

                    if (_useScale)
                    {
                        _beginScaleGoal = _transformObject.localScale;
                        _endScaleGoal = _scaleGoal;
                    }
                }
                _durationClock.ResetClock();
                _durationClock.OnFinish += EndTransformEffect;
                OnStart?.Invoke();
            }
            else
            {
                _isStart = false;
            }
        }
    }
    public bool UsePos
    {
        get { return _usePos; }
        set { _usePos = value; }
    }
    public bool UseScale
    {
        get { return _useScale; }
        set { _useScale = value; }
    }
    public Vector3 OffsetPosGoal
    {
        get { return _posGoal; }
        set { _posGoal = value; }
    }
    public Vector3 ScaleGoal
    {
        get { return _scaleGoal; }
        set { _scaleGoal = value; }
    }
    public Transform TransformObject
    {
        get { return _transformObject; }
    }


    void Reset()
    {
        _useOffset = true;
        _posGoal = new Vector3(0f, 0f, 1f);
        _scaleGoal = new Vector3(1f, 1f, 5f);
        _canDeleteThisObject = true;

        _transformObject = GetComponentInParent<Rigidbody>().gameObject.transform;
        _durationClock = GetComponent<Clock>();
    }

    void Awake()
    {
        IsStart = _isStart;
    }

    void Update()
    {
        if (_isStart)
        {
            float time = _durationClock.TimeClock;
            float process = _durationClock.TimeProcess;
            float delta = (time - process)/(time - _timeToStart);
            if(_usePos)
            {
                _transformObject.position = new Vector3(Lerp(_endPosGoal.x, _beginPosGoal.x, delta), Lerp(_endPosGoal.y, _beginPosGoal.y, delta), Lerp(_endPosGoal.z, _beginPosGoal.z, delta));
            }

            if (_useScale)
            {
                _transformObject.localScale = new Vector3(Lerp(_endScaleGoal.x, _beginScaleGoal.x, delta), Lerp(_endScaleGoal.y, _beginScaleGoal.y, delta), Lerp(_endScaleGoal.z, _beginScaleGoal.z, delta));
            }
        }
    }

    void OnDestroy()
    {
        
    }

    void EndTransformEffect()
    {
        _isStart = false;

        if (_isRollBackAtEnd)
        {
            if (_usePos)
            {
                _transformObject.position = _beginPosGoal;
            }

            if (_useScale)
            {
                _transformObject.localScale = _beginScaleGoal;
            }
        }
        else
        {
            if (_usePos)
            {
                _transformObject.position = _endPosGoal;
            }

            if (_useScale)
            {
                _transformObject.localScale = _endScaleGoal;
            }
        }
        OnFinish?.Invoke();
        _durationClock.OnFinish -= EndTransformEffect;

        if (_canDeleteThisObject)
        {
            Destroy(gameObject);
        }
    }

    public void SetStart()
    {
        IsStart = true;
    }

    public void SetStop()
    {
        IsStart = false;
        OnStop?.Invoke();
        _durationClock.OnFinish -= EndTransformEffect;
    }



}
