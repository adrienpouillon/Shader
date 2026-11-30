using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ParticleLauncher : VFXLauncher
{
    [Serializable] class VFXParticle : VFX
    {
        public ParticleSystem _particle;
    }

    [Header("Config")]
    [SerializeField] private List<VFXParticle> _vFXlist;

    public void LaunchPlay(VFXIDSO id)
    {
        LaunchAllVFXFunc(_vFXlist, id, PlayParticle, null);
    }

    void PlayParticle(VFXParticle vFXParticle, object nul)
    {
        vFXParticle._particle.Play();
    }

    public void LaunchStop(VFXIDSO id)
    {
        LaunchAllVFXFunc(_vFXlist, id, StopParticle, null);
    }

    void StopParticle(VFXParticle vFXParticle, object nul)
    {
        vFXParticle._particle.Stop();
    }
}
