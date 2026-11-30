using Spine.Unity;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public PlayerController controller;
    public SkeletonAnimation anim;
    public enum PlayerState
    {
        Idle,
        Run,
        Attack
    }

    public PlayerState currentState = PlayerState.Idle;
    public PlayerState lastState = PlayerState.Idle;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(currentState != lastState)
        {
            AnimationControl();

            lastState = currentState;
        }
    }

    public void AnimationControl()
    {
        if(currentState == PlayerState.Run)
        {
            anim.AnimationState.SetAnimation(0, "run-right", true);
        }
        if(currentState == PlayerState.Attack)
        {
            anim.AnimationState.SetAnimation(0, "idle-right", true);
        }
        if(currentState == PlayerState.Idle)
        {
            anim.AnimationState.SetAnimation(0, "idle-right", true);
        }
    }
}
