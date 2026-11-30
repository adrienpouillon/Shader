using UnityEngine;

/// <summary>
/// À placer sur SwordAura (la coque).
/// Écrit dans le matériau de l'aura où commence et où finit la lame,
/// à partir de deux repères placés à la main (BladeBase = garde, BladeTip = pointe).
/// Les valeurs sont stockées DANS le matériau : elles sont sauvegardées et ne se perdent pas.
/// </summary>
[ExecuteAlways] // Fonctionne aussi dans l'éditeur, hors Play
[RequireComponent(typeof(Renderer))]
public class SwordAura : MonoBehaviour
{
    static readonly int BladeStartId = Shader.PropertyToID("_BladeStart");
    static readonly int BladeEndId   = Shader.PropertyToID("_BladeEnd");

    [Header("Repères de la lame")]
    [Tooltip("Repère placé à la garde (début de la lame).")]
    [SerializeField] Transform _bladeBase;
    [Tooltip("Repère placé à la pointe de la lame.")]
    [SerializeField] Transform _bladeTip;

    Renderer _renderer;

    void OnEnable()
    {
        if (_renderer == null) _renderer = GetComponent<Renderer>();

        // On efface l'ancien MaterialPropertyBlock (version précédente du script) :
        // il aurait priorité sur les valeurs du matériau.
        _renderer.SetPropertyBlock(null);

        Apply();
    }

    // Appelée quand on modifie une valeur dans l'Inspector
    void OnValidate() => Apply();

#if UNITY_EDITOR
    // Hors Play : on recalcule en continu, pour suivre les repères quand tu les déplaces
    void Update()
    {
        if (!Application.isPlaying) Apply();
    }
#endif

    void Apply()
    {
        if (_bladeBase == null || _bladeTip == null) return;
        if (_renderer == null) _renderer = GetComponent<Renderer>();

        Material mat = _renderer.sharedMaterial;
        if (mat == null) return;

        // Position des repères DANS LE REPÈRE DE LA COQUE (= l'espace "Object" du shader).
        float start = transform.InverseTransformPoint(_bladeBase.position).z;
        float end   = transform.InverseTransformPoint(_bladeTip.position).z;

        // On n'écrit que si les valeurs ont changé (évite de modifier le matériau à chaque frame).
        if (Mathf.Approximately(mat.GetFloat(BladeStartId), start) &&
            Mathf.Approximately(mat.GetFloat(BladeEndId), end))
            return;

        mat.SetFloat(BladeStartId, start);
        mat.SetFloat(BladeEndId, end);

#if UNITY_EDITOR
        // Indique à Unity que le matériau a changé, pour qu'il soit bien sauvegardé.
        UnityEditor.EditorUtility.SetDirty(mat);
#endif
    }
}