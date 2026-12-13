using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public PlayerController controller;
    public SkeletonAnimation anim;
    public enum PlayerState
    {
        Idle,
        Run,
        Attack,
        Exploit,
        Dash
    }

    public enum DirectionState
    {
        Up,
        Horizontal,
        Down
    }

    public DirectionState currentDir = DirectionState.Horizontal;
    public DirectionState lastDir = DirectionState.Horizontal;
    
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
            anim.Skeleton.SetupPose();
            AnimationControl();

            lastState = currentState;
        }

        if (currentDir != lastDir && currentState == PlayerState.Run && currentState == lastState)
        {
            anim.Skeleton.SetupPose();
            AnimationControl();

            lastDir = currentDir;
        }
    }

    public void AnimationControl()
    {
        if (currentState == PlayerState.Idle)
        {
            anim.Skeleton.SetSkin("right");
            anim.Skeleton.SetupPose();
            anim.AnimationState.SetAnimation(0, "idle-right", true);
            anim.timeScale = 1.5f;
            anim.Update(0);
        }
        if (currentState == PlayerState.Run)
        {
            if(currentDir == DirectionState.Horizontal) 
            {
                anim.Skeleton.SetSkin("right");
                anim.Skeleton.SetupPose();
                anim.AnimationState.SetAnimation(0, "run-right", true);
                anim.timeScale = 1.7f;
                anim.Update(0);
            }
            else if (currentDir == DirectionState.Up) 
            {
                anim.Skeleton.SetSkin("up");
                anim.Skeleton.SetupPose();
                anim.AnimationState.SetAnimation(0, "run-up", true);
                anim.timeScale = 1.7f;
                anim.Update(0);
            }
                
        }
        if(currentState == PlayerState.Attack)
        {
            anim.Skeleton.SetSkin("right");
            anim.AnimationState.SetAnimation(0, "idle-right", true);
            anim.Skeleton.SetupPose();
        }
        if (currentState == PlayerState.Exploit)
        {
            anim.Skeleton.SetSkin("right");
            anim.Skeleton.SetupPose();
            anim.AnimationState.SetAnimation(0, "exploit", false);
            anim.timeScale = 2f;
        }
        if (currentState == PlayerState.Dash)
        {
            anim.Skeleton.SetSkin("right");
            anim.Skeleton.SetupPose();
            anim.AnimationState.SetAnimation(0, "dash", false);
            anim.timeScale = 2f;
        }
    }
}
