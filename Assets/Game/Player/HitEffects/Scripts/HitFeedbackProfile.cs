using UnityEngine;

[CreateAssetMenu(fileName = "HFP_New", menuName = "VFX/Hit Feedback Profile")]
public class HitFeedbackProfile : ScriptableObject
{
    [Header("Flash")]
    [ColorUsage(true, true)] public Color FlashColor = Color.red;
    
    [Header("Particules")]
    public GameObject ImpactVfx;
    
    public GameObject HeavyImpactVfx;
    
    [Min(1f)] public float HeavyVfxScale = 1.6f;
    
    [Min(0.1f)] public float VfxLifetime = 1f;
    
    [ColorUsage(true, true)] public Color HeavyFlashColor = Color.white;
    
    [Min(0.01f)] public float FlashDuration = 0.15f;
    
    [Min(1f)] public float HeavyDurationMultiplier = 1.5f;

    [Min(0f)] public float ImpactInset = 0.15f;
    
    public AnimationCurve FlashCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
}