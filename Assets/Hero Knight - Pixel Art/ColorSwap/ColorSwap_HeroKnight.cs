
using UnityEngine;

[ExecuteAlways]
public class ColorSwap_HeroKnight : MonoBehaviour
{
    [SerializeField] Color[] m_sourceColors;
    [SerializeField] Color[] m_newColors;

    SpriteRenderer m_spriteRenderer;
    Material m_material;

    void OnEnable()
    {
        InicializarMaterial();
        SwapDemoColors();
    }

    void Awake()
    {
        InicializarMaterial();
        SwapDemoColors();
    }

    void OnValidate()
    {
        if (m_spriteRenderer == null)
            m_spriteRenderer = GetComponent<SpriteRenderer>();

        if (m_material != null)
            SwapDemoColors();
    }

    void InicializarMaterial()
    {
        if (m_spriteRenderer == null)
            m_spriteRenderer = GetComponent<SpriteRenderer>();

        if (m_spriteRenderer == null || m_spriteRenderer.sharedMaterial == null)
            return;

        if (m_material == null)
        {
            m_material = new Material(m_spriteRenderer.sharedMaterial);
            m_spriteRenderer.material = m_material;
        }
    }

    public void SwapDemoColors()
    {
        if (m_material == null || m_sourceColors == null || m_newColors == null)
            return;

        if (m_sourceColors.Length == 0 || m_newColors.Length == 0)
            return;

        m_material.SetColor("_SourceColor", m_sourceColors[0]);
        m_material.SetColor("_NewColor", m_newColors[0]);
    }

    void OnDestroy()
    {
        if (m_material != null)
        {
            if (Application.isPlaying)
                Destroy(m_material);
            else
                DestroyImmediate(m_material);
        }
    }
}
