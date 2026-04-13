using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private PlayerController playerController;
    private FrameInteractionController frameController;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
        frameController = GetComponent<FrameInteractionController>();
    }

    void Update()
    {
        // Walking animation
        float speed = playerController.GetSpeed();
        animator.SetFloat("Speed", speed);
    }

    public void SetPush()
    {
        // ❌ Block if not attached
        if (!frameController.IsAttached()) return;

        animator.SetBool("isPushing", true);
        animator.SetBool("isPulling", false);
    }

    public void SetPull()
    {
        // ❌ Block if not attached
        if (!frameController.IsAttached()) return;

        animator.SetBool("isPushing", false);
        animator.SetBool("isPulling", true);
    }

    public void SetIdle()
    {
        animator.SetBool("isPushing", false);
        animator.SetBool("isPulling", false);
    }

    public void ForceIdle()
    {
        SetIdle();
        animator.Play("Idle");
    }
}