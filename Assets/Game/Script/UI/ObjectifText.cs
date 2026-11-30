using UnityEngine;
using static CollectableType;

public class ObjectifText : MonoBehaviour
{
    [Header("Component Required")]
    [SerializeField] private Counter _count;

    [SerializeField] private GameObject _objUI;
    [SerializeField] private GameObject _objLeaveUI;
    [SerializeField] private GameObject _UI;

    [SerializeField] int _num;

    bool _isCompleted;

    public bool IsCompleted => _isCompleted; 
    void Start()
    {
        _isCompleted = false;

        _objUI.SetActive(true);

        _objLeaveUI.SetActive(false);

        _UI.SetActive(false);

    }
    void Update()
    {
        if (_count.valueCount >= _num)
        {
            _isCompleted = true;
            _objUI.SetActive(false);
            _objLeaveUI.SetActive(true);
            _UI.SetActive(true);
        }
    }

}
