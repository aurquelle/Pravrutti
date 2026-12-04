
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [Header("Cursor Images")]
    public Texture2D normalCursor;
    public Texture2D inspectCursor;

    [Header("Cursor Hotspots")]
    public Vector2 normalHotspot = Vector2.zero;
    public Vector2 inspectHotspot = Vector2.zero;

    void Start()
    {
        SetNormalCursor();
    }

    public void SetNormalCursor()
    {
        Cursor.SetCursor(
            normalCursor,
            normalHotspot,
            CursorMode.Auto
        );
    }

    public void SetInspectCursor()
    {
        Cursor.SetCursor(
            inspectCursor,
            inspectHotspot,
            CursorMode.Auto
        );
    }
}

