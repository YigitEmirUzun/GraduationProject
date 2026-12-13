using Spine.Unity;
using Spine;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerSounds : MonoBehaviour
{
    [SerializeField] private SkeletonAnimation anim;
    public List<AudioClip> stepSounds = new List<AudioClip>();
    [SerializeField] private AudioSource source;

    private void OnEnable()
    {
        anim.AnimationState.Event += HandleEvent;
    }

    private void OnDisable()
    {
        anim.AnimationState.Event -= HandleEvent;
    }

    private void HandleEvent(TrackEntry trackEntry, Spine.Event e)
    {
        if (e.Data.Name == "footstep")
        {
            source.PlayOneShot(stepSounds[Random.Range(0,stepSounds.Count)],0.008f);
        }
    }


}
