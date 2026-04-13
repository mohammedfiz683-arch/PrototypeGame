using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 200f;

    private Vector3 targetPosition;
    private bool shouldMove = false;

    private float targetRotation = 90f;
    private bool isRotating = false;

    void Update()
    {
        HandleRotation();
        HandleMovement();
    }

    void HandleRotation()
    {
        if (!isRotating) return;

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            Quaternion.Euler(0, targetRotation, 0),
            rotationSpeed * Time.deltaTime
        );

        float angle = Quaternion.Angle(
            transform.rotation,
            Quaternion.Euler(0, targetRotation, 0)
        );

        if (angle < 1f)
        {
            isRotating = false;
            shouldMove = true;
        }
    }

    void HandleMovement()
    {
        if (!shouldMove) return;

        Vector3 current = transform.position;

        Vector3 target = new Vector3(
            targetPosition.x,
            current.y,
            current.z
        );

        transform.position = Vector3.MoveTowards(
            current,
            target,
            moveSpeed * Time.deltaTime
        );

        float distance = Mathf.Abs(current.x - target.x);

        if (distance < 0.05f)
        {
            shouldMove = false;
        }
    }

    public void MoveTo(Vector3 point)
    {
        float direction = Mathf.Sign(point.x - transform.position.x);

        if (direction != 0)
        {
            if (direction > 0)
                targetRotation = 90f;
            else
                targetRotation = -90f;
        }

        targetPosition = point;
        isRotating = true;
        shouldMove = false;
    }

    public float GetSpeed()
    {
        return shouldMove ? 1f : 0f;
    }

    // ✅ IMPORTANT FIX
    public void StopMovement()
    {
        shouldMove = false;
        isRotating = false;
    }
}