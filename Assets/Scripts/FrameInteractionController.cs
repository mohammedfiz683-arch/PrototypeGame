using UnityEngine;

public class FrameInteractionController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private bool isAttached = false;
    private bool isAttaching = false;

    private Transform attachedFrame;
    private Vector3 attachOffset;

    private Vector3 targetPosition;

    private PlayerController playerController;
    private PlayerAnimationController animController;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        animController = GetComponent<PlayerAnimationController>();
    }

    public bool IsAttached()
    {
        return isAttached;
    }

    public bool IsBusy()
    {
        return isAttaching || isAttached;
    }

    public void AttachToFrame(Transform frame)
    {
        Vector3 framePos = frame.position;

        float offset = frame.localScale.x / 2 + 0.4f;

        float playerY = transform.position.y;

        Vector3 leftSide = new Vector3(framePos.x - offset, playerY, transform.position.z);
        Vector3 rightSide = new Vector3(framePos.x + offset, playerY, transform.position.z);

        float distLeft = Vector3.Distance(transform.position, leftSide);
        float distRight = Vector3.Distance(transform.position, rightSide);

        Vector3 target = (distLeft < distRight) ? leftSide : rightSide;

        playerController.MoveTo(target);

        attachedFrame = frame;

        attachOffset = new Vector3(
            target.x - framePos.x,
            0f,
            0f
        );

        targetPosition = target;

        isAttaching = true;
    }

    public void MoveFrame(Vector3 point)
    {
        if (!isAttached) return;

        targetPosition = new Vector3(
            point.x,
            attachedFrame.position.y,
            attachedFrame.position.z
        );
    }

    public void DetachFromFrame()
    {
        isAttached = false;
        isAttaching = false;

        attachedFrame = null;

        Vector3 pos = transform.position;
        pos.y = 0f;
        transform.position = pos;

        playerController.enabled = true;

        // 🔥 Force animation reset
        animController.ForceIdle();

        Debug.Log("Detached");
    }

    void Update()
    {
        // WAIT FOR ATTACH
        if (isAttaching)
        {
            float distance = Vector3.Distance(transform.position, targetPosition);

            if (distance < 0.05f)
            {
                isAttaching = false;
                isAttached = true;

                playerController.StopMovement();
                playerController.enabled = false;
            }

            return;
        }

        // MOVE FRAME
        if (isAttached && attachedFrame != null)
        {
            Vector3 framePos = attachedFrame.position;

            Vector3 target = new Vector3(
                targetPosition.x,
                framePos.y,
                framePos.z
            );

            float frameX = framePos.x;
            float playerX = transform.position.x;
            float targetX = targetPosition.x;

            float side = playerX - frameX;
            float dir = targetX - frameX;

            if (Mathf.Abs(dir) > 0.01f)
            {
                if (side * dir < 0)
                {
                    animController.SetPush();
                }
                else
                {
                    animController.SetPull();
                }
            }
            else
            {
                animController.SetIdle();
            }

            attachedFrame.position = Vector3.MoveTowards(
                framePos,
                target,
                moveSpeed * Time.deltaTime
            );

            Vector3 pos = attachedFrame.position + attachOffset;
            pos.y = transform.position.y;

            transform.position = pos;
        }
        else
        {
            // 🔥 Ensure no push/pull when detached
            animController.SetIdle();
        }
    }
}