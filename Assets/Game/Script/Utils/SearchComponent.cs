using UnityEngine;

public class SearchComponent : MonoBehaviour
{
    public static T SearchWithParentRigidbody<T>(GameObject my)
    {
        return SearchDoubleGet<Rigidbody, T>(my);
    }

    public static T SearchWithParentAnimator<T>(GameObject my)
    {
        return SearchDoubleGet<Animator, T>(my);
    }

    public static T SearchDoubleGet<S,T>(GameObject my) where S : Component
    {
        S s = my.GetComponentInParent<S>();
        if (s != null)
        {
            return s.gameObject.GetComponentInChildren<T>();
        }
        return default(T);
    }
}
