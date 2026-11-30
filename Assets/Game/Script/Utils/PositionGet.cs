using UnityEngine;

public class PositionGet : MonoBehaviour
{
    public Vector3 MyPosition
    {
        get { return transform.position; }
    }
}
