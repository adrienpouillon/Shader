using System.Collections.Generic;
using UnityEngine;

//using static Struct;

public class TP : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] public List<Transform> _transformList;

    [SerializeField] bool _useSpawnPoint;
    //[SerializeField] bool _useSpawnRoom;
    [SerializeField] Vector3 _spawnPoint;
    //[SerializeField] RoomSO _room;

    //Cell _currenteCell;
    

    //[Header("Component optional")]
    //[SerializeField] public GenerateAutomata _generateAutomata;

    public Vector3 SpawnPoint
    {
        get { return _spawnPoint; }
        set { _spawnPoint = value; }
    }

    //public Cell CurrenteCell
    //{
    //    get { return _currenteCell; }
    //}

    void Reset()
    {
        _useSpawnPoint = true;
        //_useSpawnRoom = false;
        _spawnPoint = new Vector3(0f,0f,0f);
        //_room = null;

        //_currenteCell = null;
        //_generateAutomata = null;
    }

    void Awake()
    {
        //if (_generateAutomata == null) _generateAutomata = null;

        //_currenteCell = null;
        //if (_useSpawnRoom && _generateAutomata != null)
        //{
        ////    _generateAutomata.OnGridCreate += RefreshCurrenteCell;
        //    _generateAutomata.OnGridPrint += RefreshCurrenteCell;
        //}
    }

    void Start()      
    {
        if (_useSpawnPoint)
        {
            Teleport();
        }
    }

    void OnDestroy()
    {
        //if (_useSpawnRoom && _generateAutomata != null)
        //{
        //    _generateAutomata.OnGridCreate -= RefreshCurrenteCell;
        //    _generateAutomata.OnGridPrint -= RefreshCurrenteCell;
        //}
    }

    //public void RefreshCurrenteCell()
    //{
        //Debug.Log("refresh");
        //_currenteCell = _generateAutomata.GetRoom(_room);
        //if(_currenteCell != null && _useSpawnRoom)
        //{
        //    Debug.Log("Teleport active");
        //    _spawnPoint = _currenteCell._myCube._xyz;
        //    _useSpawnPoint = true;
        //}

        //if (_useSpawnPoint)
        //{
        //    Teleport();
        //}
    //}

    public void Teleport()
    {
        Debug.Log("Teleport");
        foreach (Transform obj in _transformList)
        {
            Debug.Log("Tp");
            obj.position = _spawnPoint;

            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.position = _spawnPoint;
            }
        }
    }
}
