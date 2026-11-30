using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class HitFeedback : MonoBehaviour
{
    static readonly int FlashColorId  = Shader.PropertyToID("_FlashColor");
    static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

    [Header("Config")]
    [SerializeField] HitFeedbackProfile _profile;

    [Header("Component Required")]
    [Tooltip("Le LifeComponent qui reçoit les dégâts.")]
    [SerializeField] LifeComponent _life;
    [Tooltip("La racine visuelle du personnage (l'objet 'Model').")]
    [SerializeField] Transform _model;

    Renderer[] _renderers;          
    MaterialPropertyBlock _propertyBlock;
    Coroutine _flashRoutine;         

    void Reset()
    {
        _life = GetComponentInChildren<LifeComponent>();
        _model = transform.Find("Model");
    }

    void Awake()
    {
        _propertyBlock = new MaterialPropertyBlock();
        _renderers = _model.GetComponentsInChildren<Renderer>();
    }
    
    void OnEnable()
    {
        if (_life != null) _life.OnHit += HandleHit;
    }
    
    void OnDisable()
    {
        if (_life != null) _life.OnHit -= HandleHit;
    }
    
    void HandleHit(HitInfo hit)
    {
        PlayFlash(hit.IsHeavy);
        SpawnImpactVfx(hit);
    }

    // ---------- FLASH ----------

    void PlayFlash(bool heavy)
    {
        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(FlashRoutine(heavy));
    }

    IEnumerator FlashRoutine(bool heavy)
    {
        Color color = heavy ? _profile.HeavyFlashColor : _profile.FlashColor;
        float duration = _profile.FlashDuration * (heavy ? _profile.HeavyDurationMultiplier : 1f);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float amount = _profile.FlashCurve.Evaluate(elapsed / duration);
            ApplyFlash(color, amount);
            
            elapsed += Time.unscaledDeltaTime;
            yield return null; 
        }

        ApplyFlash(color, 0f); 
        _flashRoutine = null;
    }
    
    void ApplyFlash(Color color, float amount)
    {
        foreach (Renderer r in _renderers)
        {
            r.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(FlashColorId, color);
            _propertyBlock.SetFloat(FlashAmountId, amount);
            r.SetPropertyBlock(_propertyBlock);
        }
    }
    
    // ---------- PARTICULES ----------

    void SpawnImpactVfx(HitInfo hit)
    {
        bool useHeavyPrefab = hit.IsHeavy && _profile.HeavyImpactVfx != null;
        GameObject prefab = useHeavyPrefab ? _profile.HeavyImpactVfx : _profile.ImpactVfx;
        if (prefab == null) return; 
        
        Quaternion rotation = hit.Direction.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(hit.Direction)
            : Quaternion.identity;
        
        Vector3 center = _model.position;
        center.y = hit.Point.y;
        Vector3 spawnPoint = Vector3.MoveTowards(hit.Point, center, _profile.ImpactInset);
        
        GameObject vfx = Instantiate(prefab, spawnPoint, rotation);
        
        if (hit.IsHeavy && !useHeavyPrefab)
            vfx.transform.localScale *= _profile.HeavyVfxScale;
        
        Destroy(vfx, _profile.VfxLifetime);
    }

    // ---------- TESTS (boutons dans l'Inspector, en Play) ----------

    [Button("Test : coup normal")]
    void TestNormalHit() => HandleHit(new HitInfo(0, GetTestPoint(), -transform.forward, false, null));

    [Button("Test : coup puissant")]
    void TestHeavyHit() => HandleHit(new HitInfo(0, GetTestPoint(), -transform.forward, true, null));
    
    Vector3 GetTestPoint() => transform.position + Vector3.up + transform.forward * 0.4f;
}