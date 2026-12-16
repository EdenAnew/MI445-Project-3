using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trashcan : MonoBehaviour, IKickable, IDashable
{
    [Tooltip("Any particles that you'd like to emit when this counts as littered.")]
    [SerializeField]
    private ParticleSystem particles;

    bool haveParticlesPlayed = false;

    // Unused
    //private int framesToKeepCurrentVelocity = 6;

    void PlayParticles()
    {
        if (particles != null && !haveParticlesPlayed)
        {
            particles.Play();
            //StartCoroutine(nameof(SetInheritVelocityOff));
            haveParticlesPlayed = true;
        }
    }

    /*IEnumerator SetInheritVelocityOff()
    {
        ParticleSystem.InheritVelocityModule inheritVelocity = particles.inheritVelocity;
        while (framesToKeepCurrentVelocity >= 0)
        {
            yield return new WaitForEndOfFrame();
            framesToKeepCurrentVelocity--;
        }

        inheritVelocity.enabled = false;
    }*/

    public void Kicked()
    {
        PlayParticles();
    }

    public void Dashed()
    {
        PlayParticles();
    }
}
