using UnityEngine;

public class InputManager : MonoBehaviour
{
    public ClickHandler clickHandler;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            clickHandler.HandleClick();
        }
    }
}