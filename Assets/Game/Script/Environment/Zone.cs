using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class Zone : MonoBehaviour
{
    /*[Header("Config")]
    [SerializeField] public float _growth;
    [SerializeField] public float _increaseTime;
    [SerializeField] public float _increaseSpeed;
    [SerializeField] int _num;
    [SerializeField] float _retressingSpeed;
    [SerializeField] float _minScale;
    [SerializeField] float _scaleEvent;
    [SerializeField] string _namePlayer;


    [Header("Component Required")]
    [SerializeField] public Transform _transform;
    [SerializeField] public List <Transform> _transformList;
    [SerializeField] public GameObject _objParent;
    [SerializeField] private Clock _clockScale;

    [Header("Event Feedback")]
    [SerializeField] UnityEvent _onTrapEvent;


    GameObject _objPlayer;
    Counter _countFound;


    bool _found;
    private bool _retressing;
    public bool Food => _found;

    void Reset()
    {
        _growth = 0.1f;
        _clockScale = GetComponent<Clock>();
        _increaseTime = 0.01f;
        _increaseSpeed = 0f;
    }

    void Start()
    {
        _found = false;
        _retressing = false;

        _clockScale.OnFinish += ZoneScale;

        _transformList.Insert(0, _transform);

        _countFound = null;
        _objPlayer = GameObject.Find(_namePlayer);
        if(_objPlayer == null)
        {
            Debug.LogWarning("Zone Player not found");
        }
        _countFound = SearchInventoryArtefact(_objPlayer);
    }
    void OnDestroy()
    {
        _clockScale.OnFinish -= ZoneScale;
    }
    
    void ZoneScale()
    {
        foreach (Transform transform in _transformList)
        {
            transform.localScale += Vector3.one * _growth * Time.deltaTime;

        }
        _clockScale.TimeClock += _increaseTime;
        _growth += _increaseSpeed;

        if (_countFound.valueCount >= _num)
        {
            _found = true;
            _retressing = true;
            _clockScale.OnFinish -= ZoneScale;
        }
    }

    Counter SearchInventoryArtefact(GameObject my)
    {
        Rigidbody rb = my.GetComponentInParent<Rigidbody>();
        if (rb != null)
        {
            InventoryGet inventoryGet = rb.gameObject.GetComponentInChildren<InventoryGet>();
            if (inventoryGet != null)
            {
                return inventoryGet._artefact.GetComponent<Counter>();
            }
        }
        return null;
    }

    void Update()
    {
        if (_retressing)
        {
            Transform transform = _transformList[0];
            transform.localScale = Vector3.MoveTowards(transform.localScale, Vector3.zero, _retressingSpeed * _growth * Time.deltaTime);

            if (transform.localScale.magnitude < _minScale)
            {
                Destroy(_objParent);
            }
            else if (transform.localScale.magnitude < _scaleEvent)
            {

                _onTrapEvent.Invoke();
            }
        }
    }*/
}