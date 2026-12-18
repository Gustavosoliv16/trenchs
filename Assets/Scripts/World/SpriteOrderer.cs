using UnityEngine;

/// <summary>
/// Passo 5 da spec: ordenação automática de sprites por Y-position (Req 8.1-8.3).
/// Aplica sortingOrder baseado na posição Y para simular profundidade.
/// Deve ser adicionado a qualquer GameObject com SpriteRenderer.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteOrderer : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    float lastY;
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void LateUpdate()
    {
        // Atualizar sortingOrder quando Y mudar significativamente
        // (usar unidade inteira para evitar tremulação)
        int newOrder = -(int)Mathf.Round(transform.position.y * 100f) / 100;
        if (Mathf.Abs(transform.position.y - lastY) > 0.01f)
        {
            spriteRenderer.sortingOrder = newOrder;
            lastY = transform.position.y;
        }
    }
}
