using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Footprint : MonoBehaviour
{
    static readonly int SpawnTimeId      = Shader.PropertyToID("_SpawnTime");
    static readonly int VisibleDurationId = Shader.PropertyToID("_VisibleDuration");
    static readonly int FadeDurationId    = Shader.PropertyToID("_FadeDuration");

    [Header("Debug")]
    [SerializeField] float _debugReplayInterval = 0f;

    Renderer _renderer;
    MaterialPropertyBlock _propertyBlock;
    float _nextReplayTime; // Prochain replay (mode debug)
    float _deathTime;      // Moment où l'empreinte est totalement invisible

    void Awake()
    {
        Init();
    }

    void OnEnable()
    {
        Play();
    }

    void Update()
    {
        // Mode debug : on rejoue en boucle, sans jamais supprimer.
        if (_debugReplayInterval > 0f)
        {
            if (Time.time >= _nextReplayTime) Play();
            return;
        }

        // Mode normal : une fois l'animation de disparition terminée, on supprime.
        if (Time.time >= _deathTime)
        {
            Destroy(gameObject);
        }
    }
    
    [ContextMenu("Play")]
    public void Play()
    {
        Init();

        float now = Time.time; // Même horloge que le node Time du Shader Graph (URP, Play mode)

        _renderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetFloat(SpawnTimeId, now);
        _renderer.SetPropertyBlock(_propertyBlock);

        _nextReplayTime = now + _debugReplayInterval;
        _deathTime = now + GetLifetime();
        
        //Debug.Log($"[Footprint] Durée de vie calculée : {GetLifetime()} s", this);
    }
    
    float GetLifetime()
    {
        Material mat = _renderer.sharedMaterial;
        return mat.GetFloat(VisibleDurationId) + mat.GetFloat(FadeDurationId);
    }

    void Init()
    {
        if (_renderer == null) _renderer = GetComponent<Renderer>();
        if (_propertyBlock == null) _propertyBlock = new MaterialPropertyBlock();
    }
}