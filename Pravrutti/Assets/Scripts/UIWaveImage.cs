using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;
using System.Collections.Generic;

[RequireComponent(typeof(Image))]
[AddComponentMenu("UI/Effects/UI Wave Effect")]
public class UIWaveEffect : BaseMeshEffect
{
    [Header("Wave Settings")]
    [SerializeField] private float waveAmplitude = 12f;
    [SerializeField] private float waveFrequency = 2f;
    [SerializeField] private float waveSpeed = 2f;

    [Header("Secondary Distortion")]
    [SerializeField] private float secondaryAmplitude = 3f;
    [SerializeField] private float secondaryFrequency = 1.5f;

    [Header("Mesh Quality")]
    [SerializeField] private int horizontalSegments = 64;
    [SerializeField] private int verticalSegments = 24;

    private Image targetImage;

    protected override void OnEnable()
    {
        base.OnEnable();

        targetImage = GetComponent<Image>();
        graphic.SetVerticesDirty();
    }

    private void Update()
    {
        if (graphic != null)
            graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || targetImage == null)
            return;

        if (targetImage.sprite == null ||
            targetImage.type != Image.Type.Simple)
            return;

        Rect rect = targetImage.GetPixelAdjustedRect();
        Vector4 uv = DataUtility.GetOuterUV(targetImage.sprite);

        int hSegments = Mathf.Max(8, horizontalSegments);
        int vSegments = Mathf.Max(4, verticalSegments);

        vh.Clear();

        for (int y = 0; y <= vSegments; y++)
        {
            for (int x = 0; x <= hSegments; x++)
            {
                float u = (float)x / hSegments;
                float v = (float)y / vSegments;

                float phase =
                    u * waveFrequency * Mathf.PI * 2f
                    + Time.unscaledTime * waveSpeed;

                float yOffset =
                    Mathf.Sin(phase) * waveAmplitude;

                float xOffset =
                    Mathf.Sin(
                        phase * secondaryFrequency +
                        v * Mathf.PI * 2f
                    ) * secondaryAmplitude;

                Vector3 position = new Vector3(
                    Mathf.Lerp(rect.xMin, rect.xMax, u) + xOffset,
                    Mathf.Lerp(rect.yMin, rect.yMax, v) + yOffset,
                    0f
                );

                Vector2 textureUV = new Vector2(
                    Mathf.Lerp(uv.x, uv.z, u),
                    Mathf.Lerp(uv.y, uv.w, v)
                );

                vh.AddVert(
                    position,
                    targetImage.color,
                    textureUV
                );
            }
        }

        for (int y = 0; y < vSegments; y++)
        {
            for (int x = 0; x < hSegments; x++)
            {
                int current = y * (hSegments + 1) + x;

                int bottomLeft = current;
                int bottomRight = current + 1;
                int topLeft = current + hSegments + 1;
                int topRight = topLeft + 1;

                vh.AddTriangle(
                    bottomLeft,
                    bottomRight,
                    topLeft
                );

                vh.AddTriangle(
                    bottomRight,
                    topRight,
                    topLeft
                );
            }
        }
    }
}
