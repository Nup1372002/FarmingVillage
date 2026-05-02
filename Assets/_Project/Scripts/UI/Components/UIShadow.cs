using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class UIShadow : Shadow
{
    [SerializeField]
    [Tooltip("Tạo độ dày bằng cách lấp đầy khoảng trống giữa text và shadow (Solid Shadow).")]
    private bool m_SolidShadow = false;

    [SerializeField, ShowIf("m_SolidShadow", true)]
    [Range(1, 20)]
    [Tooltip("Số lượng bản sao để lấp đầy khoảng trống (độ dày/chiều sâu của shadow).")]
    private int m_SolidSteps = 5;

    [SerializeField]
    [Tooltip("Làm bóng to ra/dày hơn so với text gốc (Thick Shadow).")]
    private bool m_ThickShadow = false;

    [SerializeField, ShowIf("m_ThickShadow", true)]
    [Range(0f, 10f)]
    [Tooltip("Độ lan rộng của bóng (Spread).")]
    private float m_Spread = 2f;

    [SerializeField, ShowIf("m_ThickShadow", true)]
    [Range(4, 16)]
    [Tooltip("Độ mịn của viền bóng (Resolution).")]
    private int m_SpreadResolution = 8;

    private List<UIVertex> m_Verts = new List<UIVertex>();

    public bool SolidShadow
    {
        get { return m_SolidShadow; }
        set
        {
            m_SolidShadow = value;
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public int SolidSteps
    {
        get { return m_SolidSteps; }
        set
        {
            m_SolidSteps = Mathf.Clamp(value, 1, 20);
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public bool ThickShadow
    {
        get { return m_ThickShadow; }
        set
        {
            m_ThickShadow = value;
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public float Spread
    {
        get { return m_Spread; }
        set
        {
            m_Spread = Mathf.Clamp(value, 0f, 10f);
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public int SpreadResolution
    {
        get { return m_SpreadResolution; }
        set
        {
            m_SpreadResolution = Mathf.Clamp(value, 4, 16);
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive())
            return;

        m_Verts.Clear();
        vh.GetUIVertexStream(m_Verts);

        if (m_Verts.Count == 0)
            return;

        int originalVertCount = m_Verts.Count;
        int start = 0;
        int end = originalVertCount;

        if (m_ThickShadow && m_Spread > 0)
        {
            float angleStep = 360f / m_SpreadResolution;
            int steps = m_SolidShadow ? m_SolidSteps : 1;

            // Vẽ từ xa về gần (từ steps về 1) để lớp xa nhất nằm dưới cùng
            for (int step = steps; step >= 1; step--)
            {
                float ratio = m_SolidShadow ? ((float)step / steps) : 1f;
                float currentDx = effectDistance.x * ratio;
                float currentDy = effectDistance.y * ratio;

                for (int i = 0; i < m_SpreadResolution; i++)
                {
                    if ((end - start) + m_Verts.Count > 60000) goto BreakLoops;

                    float angle = i * angleStep * Mathf.Deg2Rad;
                    float px = currentDx + Mathf.Cos(angle) * m_Spread;
                    float py = currentDy + Mathf.Sin(angle) * m_Spread;

                    ApplyShadowZeroAlloc(m_Verts, effectColor, start, end, px, py);
                    start = end;
                    end = m_Verts.Count;
                }
            }
        BreakLoops:;
        }
        else if (m_SolidShadow)
        {
            // Vẽ từ xa về gần để lấp đầy khoảng trống
            for (int i = m_SolidSteps; i >= 1; i--)
            {
                if ((end - start) + m_Verts.Count > 60000) break;

                float ratio = (float)i / m_SolidSteps;
                float dx = effectDistance.x * ratio;
                float dy = effectDistance.y * ratio;

                ApplyShadowZeroAlloc(m_Verts, effectColor, start, end, dx, dy);
                start = end;
                end = m_Verts.Count;
            }
        }
        else
        {
            // Mặc định
            if ((end - start) + m_Verts.Count <= 60000)
            {
                ApplyShadowZeroAlloc(m_Verts, effectColor, start, end, effectDistance.x, effectDistance.y);
            }
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(m_Verts);
        m_Verts.Clear();
    }
}