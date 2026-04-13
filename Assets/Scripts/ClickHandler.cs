using UnityEngine;

public class ClickHandler : MonoBehaviour
{
    public Camera mainCamera;
    public PlayerController playerController;
    public FrameInteractionController frameController;

    public GameObject frame;

    private float lastClickTime = 0f;
    public float doubleClickDelay = 0.3f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            float timeSinceLastClick = Time.time - lastClickTime;

            if (timeSinceLastClick <= doubleClickDelay)
            {
                HandleDoubleClick();
            }
            else
            {
                HandleClick();
            }

            lastClickTime = Time.time;
        }
    }

    public void HandleClick()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.forward, Vector3.zero);
        float distance;

        if (plane.Raycast(ray, out distance))
        {
            Vector3 worldPoint = ray.GetPoint(distance);

            RaycastHit hit;

            // CLICK FRAME
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Frame"))
                {
                    frameController.AttachToFrame(frame.transform);
                    return;
                }
            }

            if (frameController.IsBusy())
            {
                frameController.MoveFrame(worldPoint);
            }
            else
            {
                playerController.MoveTo(worldPoint);
            }
        }
    }

    void HandleDoubleClick()
    {
        frameController.DetachFromFrame();
    }
}