using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIOutline : Outline
{
    [SerializeField]
    [Range(4, 32)]
    [Tooltip("Số lượng bản sao viền quanh text (càng cao càng mịn nhưng tốn hiệu năng hơn).")]
    private int m_Resolution = 8;

    [SerializeField]
    [Range(1, 10)]
    [Tooltip("Dùng cho viền rất dày, tăng giá trị này để lấp đầy khoảng trống bên trong viền.")]
    private int m_ThicknessLayers = 1;

    public int Resolution
    {
        get { return m_Resolution; }
        set
        {
            m_Resolution = Mathf.Clamp(value, 4, 32);
            if (graphic != null)
                graphic.SetVerticesDirty();
        }
    }

    public int ThicknessLayers
    {
        get { return m_ThicknessLayers; }
        set
        {
            m_ThicknessLayers = Mathf.Clamp(value, 1, 10);
            if (graphic != null)
                graphic.SetVerticesDirty();
        }
    }

    private List<UIVertex> m_Verts = new List<UIVertex>();

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive())
            return;

        m_Verts.Clear();
        vh.GetUIVertexStream(m_Verts);

        if (m_Verts.Count == 0)
            return;

        int originalVertCount = m_Verts.Count;

        // Tránh lỗi quá giới hạn 65000 vertex của Mesh trong Unity
        int totalCopies = m_Resolution * m_ThicknessLayers;
        if (originalVertCount * (totalCopies + 1) > 60000)
        {
            totalCopies = (60000 / originalVertCount) - 1;
            if (totalCopies < 1) totalCopies = 1;
        }

        int start = 0;
        int end = originalVertCount;
        float angleStep = 360f / m_Resolution;

        for (int l = 1; l <= m_ThicknessLayers; l++)
        {
            float radiusRatio = (float)l / m_ThicknessLayers;
            float layerDistX = effectDistance.x * radiusRatio;
            float layerDistY = effectDistance.y * radiusRatio;

            for (int i = 0; i < m_Resolution; i++)
            {
                // Giới hạn an toàn vertex
                if ((end - start) + m_Verts.Count > 60000) break;

                float angle = i * angleStep * Mathf.Deg2Rad;
                float dx = Mathf.Cos(angle) * layerDistX;
                float dy = Mathf.Sin(angle) * layerDistY;

                ApplyShadowZeroAlloc(m_Verts, effectColor, start, end, dx, dy);
                start = end;
                end = m_Verts.Count;
            }
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(m_Verts);
        m_Verts.Clear();
    }
}