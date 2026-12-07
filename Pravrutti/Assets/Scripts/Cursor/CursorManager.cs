
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [Header("Cursor Images")]
    public Texture2D normalCursor;
    public Texture2D inspectCursor;

    [Header("Cursor Sizes")]
    public int normalWidth = 32;
    public int normalHeight = 32;

    public int inspectWidth = 48;
    public int inspectHeight = 48;

    [Header("Cursor Hotspots")]
    public Vector2 normalHotspot = Vector2.zero;
    public Vector2 inspectHotspot = Vector2.zero;

    private Texture2D resizedNormalCursor;
    private Texture2D resizedInspectCursor;

    void Start()
    {
        resizedNormalCursor = ResizeCursor(
            normalCursor, normalWidth, normalHeight
        );

        resizedInspectCursor = ResizeCursor(
            inspectCursor, inspectWidth, inspectHeight
        );

        SetNormalCursor();
    }

    private Texture2D ResizeCursor(Texture2D original, int width, int height)
    {
        if (original == null)
            return null;

        RenderTexture renderTexture = RenderTexture.GetTemporary(
            width, height, 0
        );

        Graphics.Blit(original, renderTexture);

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = renderTexture;

        Texture2D resized = new Texture2D(
            width, height, TextureFormat.RGBA32, false
        );

        resized.ReadPixels(
            new Rect(0, 0, width, height), 0, 0
        );

        resized.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(renderTexture);

        return resized;
    }

    public void SetNormalCursor()
    {
        Cursor.SetCursor(
            resizedNormalCursor,
            normalHotspot,
            CursorMode.Auto
        );
    }

    public void SetInspectCursor()
    {
        Cursor.SetCursor(
            resizedInspectCursor,
            inspectHotspot,
            CursorMode.Auto
        );
    }

    private void OnDestroy()
    {
        if (resizedNormalCursor != null)
            Destroy(resizedNormalCursor);

        if (resizedInspectCursor != null)
            Destroy(resizedInspectCursor);
    }
}
