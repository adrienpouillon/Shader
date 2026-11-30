using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class VFXLauncher : MonoBehaviour
{
    protected class VFX
    {
        public string _name;
        public VFXIDSO _id;
    }

    protected virtual void LaunchFirstVFXFunc<T>(List<T> vFXlist, VFXIDSO id, Action<T, object> funcLaunch, object otherParamFunc) where T : VFX
    {
        T vFX = vFXlist.FirstOrDefault(i => i._id == id);
        if (vFX == null)
        {
            return;
        }
        funcLaunch(vFX, otherParamFunc);
    }

    protected virtual void LaunchAllVFXFunc<T>(List<T> vFXlist, VFXIDSO id, Action<T, object> funcLaunch, object otherParamFunc) where T : VFX
    {
        foreach (T vFX in vFXlist.Where(i => i._id == id))
        {
            funcLaunch(vFX, otherParamFunc);
        }
    }
}
