using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CursorController : MonoBehaviour
{
    private void Start()
    {
        UnlockCursor();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //按下esc
        {
            UnlockCursor();
        }
        else if (Input.GetMouseButtonDown(0)) //按下鼠标左键
        {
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
