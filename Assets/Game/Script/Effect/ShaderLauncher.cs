using System;
using System.Collections.Generic;
using UnityEngine;

public class ShaderLauncher : VFXLauncher
{
    [Serializable]
    class VFXShader : VFX
    {
        public enum TypeParam
        {
            None,
            Float,
            Vector2,
            Vector3,
            Vector4,
            Texture2D,
            Color,
        }
        public Renderer _rendererMesh;
        public string _nameParamOfRendererMesh;
        public TypeParam _param;
        //private MaterialPropertyBlock _blockRendererMesh;

        /*public MaterialPropertyBlock BlockRendererMesh
        {
            get 
            {
                if (_blockRendererMesh == null)
                {
                    _blockRendererMesh = new MaterialPropertyBlock();
                    //SwitchSetTypeParam(_param, 0f);
                    _rendererMesh.SetPropertyBlock(_blockRendererMesh);
                }
                return _blockRendererMesh;
            }
        }*/

        public void SetParamInPropertyBlock(object valueParam)
        {
            SwitchSetTypeParam(_param, valueParam);
        }

        public object GetParamOfPropertyBlock()
        {
            return SwitchGetTypeParam(_param);
        }

        public void SwitchSetTypeParam(TypeParam typeParam, object var)
        {
            switch (typeParam)
            {
                case TypeParam.Float:
                    if (var is float)
                    {
                        //BlockRendererMesh
                        _rendererMesh.material.SetFloat(_nameParamOfRendererMesh, (float)var);
                    }
                    else
                    {
                        Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.Float but var is not a float");
                    }
                    break;
                case TypeParam.Vector2:
                    if (var is Vector2)
                    {
                        Vector2 v = (Vector2)var;
                        _rendererMesh.material.SetVector(_nameParamOfRendererMesh, new Vector4(v.x, v.y, 0f, 0f));
                    }
                    else
                    {
                        Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.Vector2 but var is not a Vector2");
                    }
                    break;
                case TypeParam.Vector3:
                    if (var is Vector3)
                    {
                        Vector3 v = (Vector3)var;
                        _rendererMesh.material.SetVector(_nameParamOfRendererMesh, new Vector4(v.x, v.y, v.z, 0f));
                    }
                    else
                    {
                        Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.Vector3 but var is not a Vector3");
                    }
                    break;
                case TypeParam.Vector4:
                    if (var is Vector4)
                    {
                        //BlockRendererMesh
                        _rendererMesh.material.SetVector(_nameParamOfRendererMesh, (Vector4)var);
                    }
                    else
                    {
                        Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.Vector4 but var is not a Vector4");
                    }
                    break;
                case TypeParam.Color:
                    if (var is Color)
                    {
                        //BlockRendererMesh
                        _rendererMesh.material.SetColor(_nameParamOfRendererMesh, (Color)var);
                    }
                    else
                    {
                        Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.Color but var is not a Color");
                    }
                    break;
                case TypeParam.Texture2D:
                    if (var is Texture2D)
                    {
                        //BlockRendererMesh
                        _rendererMesh.material.SetTexture(_nameParamOfRendererMesh, (Texture2D)var);
                    }
                    else
                    {
                        Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.Texture2D but var is not a Texture2D");
                    }
                    break;
                default:
                    Debug.LogWarning("Use SwitchSetTypeParam with TypeParam.None, so is not valide");
                    break;
            }
            //_rendererMesh.SetPropertyBlock(BlockRendererMesh);
        }

        public object SwitchGetTypeParam(TypeParam typeParam)
        {
            switch (typeParam)
            {
                case TypeParam.Float:
                    return //BlockRendererMesh
                           _rendererMesh.material.GetFloat(_nameParamOfRendererMesh);
                case TypeParam.Vector2:
                    return _rendererMesh.material.GetVector(_nameParamOfRendererMesh);
                case TypeParam.Vector3:
                    return _rendererMesh.material.GetVector(_nameParamOfRendererMesh);
                case TypeParam.Vector4:
                    return //BlockRendererMesh
                           _rendererMesh.material.GetVector(_nameParamOfRendererMesh);
                case TypeParam.Color:
                    return //BlockRendererMesh
                           _rendererMesh.material.GetColor(_nameParamOfRendererMesh);
                case TypeParam.Texture2D:
                    return //BlockRendererMesh
                           _rendererMesh.material.GetTexture(_nameParamOfRendererMesh);
            }
            Debug.LogWarning("Use SwitchGetTypeParam with TypeParam.None, so is not valide");
            return null;
        }

        static public Vector4 SwitchGetVector4InValue(object value)
        {
            switch (value)
            {
                case float f:
                    return new Vector4(f, 0f, 0f, 0f);
                case Vector2 v2:
                    return new Vector4(v2.x, v2.y, 0f, 0f);
                case Vector3 v3:
                    return new Vector4(v3.x, v3.y, v3.z, 0f);
                case Vector4 v4:
                    return v4;
                case Color c:
                    return new Vector4(c.r, c.g, c.b, c.a);
                default:
                    Debug.LogWarning("Use SwitchGetVector4InValue with no float, Vector2, Vector3, Vector4 or color, so is not valide");
                    return default;
            }
        }
    }

    [Header("Config")]
    [SerializeField] private List<VFXShader> _vFXlist;

    struct ParamAsyncLerp
    {
        public object _startValue;
        public float _duration;
        public object _endValue;
        public Action _onUpdate;
        public Action _onFinish;
    }

    public void SetVariable(VFXIDSO id, object value)
    {
        LaunchAllVFXFunc(_vFXlist, id, SetVariable, value);
    }

    void SetVariable(VFXShader vFXShader, object otherParamFunc)
    {
        vFXShader.SetParamInPropertyBlock(otherParamFunc);
    }

    public void LaunchAsyncLerp(VFXIDSO id, object startValue, float duration, object endValue, Action onUpdate, Action onFinish)
    {
        ParamAsyncLerp param = new ParamAsyncLerp();
        param._startValue = startValue;
        param._duration = duration;
        param._endValue = endValue;
        param._onUpdate = onUpdate;
        param._onFinish = onFinish;

        LaunchAllVFXFunc(_vFXlist, id, ParamTwingAsync, (object)param);
    }

    async void ParamTwingAsync(VFXShader vFXShader, object otherParamFunc)
    {
        ParamAsyncLerp param = (ParamAsyncLerp)otherParamFunc;
        object startValue = param._startValue;
        float duration = param._duration;
        object endValue = param._endValue;
        Action onUpdate = param._onUpdate;
        Action onFinish = param._onFinish;

        if (startValue is Texture2D || endValue is Texture2D)
        {
            Debug.LogWarning("Use ParamTwingAsync with Texture2D, so is not valide");
            return;
        }

        if(startValue.GetType() != endValue.GetType())
        {
            Debug.LogWarning("Use ParamTwingAsync with T start and U end, such as type T != U, so is not valide");
            return;
        }

        float startTime = Time.time;
        vFXShader.SetParamInPropertyBlock(startValue);

        while (Time.time < startTime + duration)
        {
            Vector4 vector4Start = VFXShader.SwitchGetVector4InValue(startValue);
            Vector4 vector4End = VFXShader.SwitchGetVector4InValue(endValue);
            float valueX = Mathf.Lerp(vector4Start.x, vector4End.x, (Time.time - startTime) / duration);
            float valueY = Mathf.Lerp(vector4Start.y, vector4End.y, (Time.time - startTime) / duration);
            float valueZ = Mathf.Lerp(vector4Start.z, vector4End.z, (Time.time - startTime) / duration);
            float valueW = Mathf.Lerp(vector4Start.w, vector4End.w, (Time.time - startTime) / duration);
            Vector4 vectorLerp = new Vector4(valueX, valueY, valueZ, valueW);
            switch(vFXShader._param)
            {
                case VFXShader.TypeParam.Float:
                    vFXShader.SetParamInPropertyBlock(vectorLerp.x);
                    break;
                case VFXShader.TypeParam.Vector2:
                    vFXShader.SetParamInPropertyBlock(new Vector2(vectorLerp.x, vectorLerp.y));
                    break;
                case VFXShader.TypeParam.Vector3:
                    vFXShader.SetParamInPropertyBlock(new Vector3(vectorLerp.x, vectorLerp.y, vectorLerp.z));
                    break;
                case VFXShader.TypeParam.Vector4:
                    vFXShader.SetParamInPropertyBlock(new Vector4(vectorLerp.x, vectorLerp.y, vectorLerp.z, vectorLerp.w));
                    break;
                case VFXShader.TypeParam.Color:
                    vFXShader.SetParamInPropertyBlock(new Vector4(vectorLerp.x, vectorLerp.y, vectorLerp.z, vectorLerp.w));
                    break;
                case VFXShader.TypeParam.Texture2D:
                    Debug.LogWarning("Use ParamTwingAsync with Texture2D, so is not valide");
                    break;
            }
            
            onUpdate();

            await Awaitable.NextFrameAsync();
        }

        vFXShader.SetParamInPropertyBlock(endValue);
        onFinish();
        return;
    }

    public void VoidFunc()
    {

    }
}
