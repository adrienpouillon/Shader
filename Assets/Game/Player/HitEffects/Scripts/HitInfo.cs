using UnityEngine;

public struct HitInfo
{
    public int Damage;           
    public Vector3 Point;     
    public Vector3 Direction;   
    public bool IsHeavy;        
    public GameObject Attacker;  

    public HitInfo(int damage, Vector3 point, Vector3 direction, bool isHeavy, GameObject attacker)
    {
        Damage = damage;
        Point = point;
        Direction = direction;
        IsHeavy = isHeavy;
        Attacker = attacker;
    }
}