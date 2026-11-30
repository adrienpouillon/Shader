using UnityEngine;

public static class Creator
{
    public static GameObject Create(GameObject prefab)
    {
        GameObject gameObject = GameObject.Instantiate(prefab);
        return gameObject;
    }
    public static GameObject Create(GameObject prefab, Vector3 pos, Vector3 scale)
    {
        GameObject gameObject = GameObject.Instantiate(prefab);
        gameObject.transform.position = pos;
        gameObject.transform.localScale = scale;
        return gameObject;
    }
    public static GameObject Create(GameObject prefab, Transform transformParent)
    {
        GameObject gameObject = GameObject.Instantiate(prefab, transformParent);
        return gameObject;
    }
    public static GameObject Create(GameObject prefab, Transform transformParent, Vector3 pos, Vector3 scale)
    {
        GameObject gameObject = GameObject.Instantiate(prefab, transformParent);
        gameObject.transform.position = pos;
        gameObject.transform.localScale = scale;
        return gameObject;
    }
    public static GameObject Create(GameObject prefab, Transform transformParent, Vector3 pos, Quaternion rot, Vector3 scale)
    {
        GameObject gameObject = GameObject.Instantiate(prefab, pos, rot, transformParent);
        gameObject.transform.localScale = scale;
        return gameObject;
    }

    public static GameObject Create(GameObject prefab, Transform transformParent, Vector3 pos, Vector3 rot, Vector3 scale)
    {
        GameObject gameObject = GameObject.Instantiate(prefab, transformParent);
        gameObject.transform.position = pos;
        gameObject.transform.Rotate(rot);
        gameObject.transform.localScale = scale;
        return gameObject;
    }

}
