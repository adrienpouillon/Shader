using System;
using UnityEngine;

public class Move : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] Vector3 _direction;
    [SerializeField] Vector3 _velocity;
    [SerializeField] bool _lockPos;

    [SerializeField] GameObject _objectParent;
    [SerializeField] Space _spaceTranslate;

    Alterable<Vector3> OnPrevTranslate;

    public Action OnTranslate;

    public Alterable<Vector3> PrevTranslate { get { return OnPrevTranslate; } }

    public void AddPrevTranslate(Func<Vector3, Vector3> funcPrevTranslate)
    {
        PrevTranslate.AddCustomAlteration(funcPrevTranslate);
    }

    public IAlterationID AddPrevTranslate(Func<Vector3, Vector3> funcPrevTranslate, int layer)
    {
        return PrevTranslate.AddCustomAlteration(funcPrevTranslate, layer);
    }

    public void RemovePrevTranslate(IAlterationID alterationID)
    {
        PrevTranslate.RemoveAlteration(alterationID);
    }

    public Vector3 Direction { get { return _direction; } set { _direction = value; } }
    public Vector3 Velocity { get { return _velocity; } set { _velocity = value; } }
    public bool LockPos { get { return _lockPos; } set { _lockPos = value; } }
    public Space SpaceTranslate { get { return _spaceTranslate; } set { _spaceTranslate = value; } }

    void Reset()
    {
        _direction = new Vector3(1f, 1f, 1f);
        _velocity = new Vector3(1f, 1f, 1f);
        _lockPos = false;
    }

    void Awake()
    {
        OnPrevTranslate = new Alterable<Vector3>(Vector3.zero);
    }

    void Update()
    {
        if (_lockPos)
        {
            return;
        }
        Translate();

    }

    public void Translate()
    {
        Translate(_direction, _velocity, _spaceTranslate);
    }

    public void Translate(Vector3 _direction, Vector3 _velocity, Space spaceTranslate)
    {
        if (_objectParent == null)
        {
            return;
        }
        Vector3 offset = new Vector3(_direction.x * _velocity.x, _direction.y * _velocity.y, _direction.z * _velocity.z);
        if(OnPrevTranslate != null)
        {
            offset = OnPrevTranslate.Value(offset);
        }

        Vector3 translate = offset * Time.deltaTime;
        _objectParent.transform.Translate(translate, spaceTranslate);
        OnTranslate?.Invoke();
    }


}
