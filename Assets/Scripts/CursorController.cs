using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CursorController : MonoBehaviour
{
    public bool LockedThisFrame { get; private set; }

    private void Start()
    {
        UnlockCursor();
    }
    private void Update()
    {
        LockedThisFrame = false;

        if (Input.GetKeyDown(KeyCode.Escape)) //按下esc
        {
            UnlockCursor();
        }
        else if (Input.GetMouseButtonDown(0)) //按下鼠标左键
        {
            if(Cursor.lockState != CursorLockMode.Locked)
            {
                LockedThisFrame = true;
            }
            LockCursor();
        }
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            UnlockCursor();
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}
