using UnityEngine;

/// <summary>
/// Câmera fixa da defesa (spec seção 3): enquadra pelo menos 24 x 13,5 unidades.
/// Em 16:9 o enquadramento é exato; em telas mais largas ou mais altas, a câmera
/// amplia só o necessário para nunca mostrar menos que a área de referência.
/// O modo de seguimento (saída) entra no passo 9.
/// </summary>
[RequireComponent(typeof(Camera))]
public class FixedFieldCamera : MonoBehaviour
{
    [SerializeField] Vector2 minViewSize = new Vector2(24f, 13.5f);

    Camera cam;
    int lastWidth;
    int lastHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        Apply();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
            Apply();
    }

    void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (lastHeight <= 0) return;

        float aspect = (float)lastWidth / lastHeight;

        // orthographicSize é a metade da altura visível.
        float sizeForHeight = minViewSize.y * 0.5f;
        float sizeForWidth = minViewSize.x * 0.5f / aspect;
        cam.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
    }
}
