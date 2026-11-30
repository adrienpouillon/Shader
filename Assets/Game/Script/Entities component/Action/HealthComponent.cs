using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [Header("Component Required")]
    [SerializeField] Inventory _coinInventory;
    [SerializeField] LifeComponent _life;

    private void Reset()
    {
        _coinInventory = GetComponent<Inventory>();
        _life = GetComponent<LifeComponent>();
    }
    void Start()
    {
        /*_coinInventory._onRecoltExpCoin += _life.DefaultHealth;
        _coinInventory._onRecoltMuchExpCoin += _life.AllHealth;*/
    }

    void OnDestroy()
    {
        /*_coinInventory._onRecoltExpCoin -= _life.DefaultHealth;
        _coinInventory._onRecoltMuchExpCoin -= _life.AllHealth;*/
    }
}
