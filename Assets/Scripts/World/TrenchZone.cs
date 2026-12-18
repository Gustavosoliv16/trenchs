using UnityEngine;

/// <summary>
/// Trincheira (spec seções 3 e 4.2). Uma caixa centrada neste objeto, com:
/// - um trilho vertical (eixo Y) onde o jogador anda lá dentro;
/// - um parapeito na borda direita, por onde o jogador sai e entra;
/// - paredes de limite nos 4 lados, que impedem o jogador de entrar no campo
///   de qualquer outro jeito (as paredes são criadas em código no Awake).
/// Mantenha a escala deste objeto em (1, 1, 1): o tamanho vem do campo "size".
/// </summary>
public class TrenchZone : MonoBehaviour
{
    [Tooltip("Largura e altura da trincheira, em unidades.")]
    [SerializeField] Vector2 size = new Vector2(5f, 11f);

    [Tooltip("Espessura das paredes de limite.")]
    [SerializeField, Min(0.1f)] float wallThickness = 0.4f;

    [Tooltip("Distância do trilho até a parede do parapeito. Precisa ser maior que o raio do jogador.")]
    [SerializeField, Min(0f)] float railInset = 0.9f;

    [Tooltip("Folga entre o parapeito e o ponto onde o jogador reaparece ao sair.")]
    [SerializeField, Min(0f)] float exitGap = 0.1f;

    [Tooltip("Distância extra (além do raio do jogador) em que ele ainda conta como 'encostado' no parapeito.")]
    [SerializeField, Min(0f)] float enterReach = 0.25f;

    Collider2D frontWall;

    /// <summary>Parede do parapeito. O jogador a ignora durante Saindo/Entrando.</summary>
    public Collider2D FrontWall => frontWall;

    float Left => transform.position.x - size.x * 0.5f;
    float Right => transform.position.x + size.x * 0.5f;
    float Bottom => transform.position.y - size.y * 0.5f;
    float Top => transform.position.y + size.y * 0.5f;

    /// <summary>Posição X do trilho.</summary>
    public float RailX => Right - wallThickness - railInset;

    float InnerMinY => Bottom + wallThickness;
    float InnerMaxY => Top - wallThickness;

    void Awake()
    {
        BuildWalls();
    }

    void BuildWalls()
    {
        Vector2 c = transform.position;
        float t = wallThickness;

        frontWall = CreateWall("Parapeito", new Vector2(Right - t * 0.5f, c.y), new Vector2(t, size.y));
        CreateWall("Fundo", new Vector2(Left + t * 0.5f, c.y), new Vector2(t, size.y));
        CreateWall("Limite Superior", new Vector2(c.x, Top - t * 0.5f), new Vector2(size.x, t));
        CreateWall("Limite Inferior", new Vector2(c.x, Bottom + t * 0.5f), new Vector2(size.x, t));
    }

    Collider2D CreateWall(string wallName, Vector2 center, Vector2 wallSize)
    {
        var go = new GameObject(wallName);
        go.transform.SetParent(transform);
        go.transform.position = center;
        var box = go.AddComponent<BoxCollider2D>();
        box.size = wallSize;
        return box;
    }

    /// <summary>O ponto está dentro da caixa da trincheira?</summary>
    public bool Contains(Vector2 point)
    {
        return point.x >= Left && point.x <= Right && point.y >= Bottom && point.y <= Top;
    }

    /// <summary>
    /// O jogador (no campo) está encostado no parapeito, na altura da abertura?
    /// </summary>
    public bool IsAtParapetFront(Vector2 position, float playerRadius)
    {
        bool closeEnough = position.x >= Right && position.x <= Right + playerRadius + enterReach;
        bool inOpening = position.y >= InnerMinY && position.y <= InnerMaxY;
        return closeEnough && inOpening;
    }

    /// <summary>Ponto do trilho mais próximo da altura Y dada, sem encostar nas paredes.</summary>
    public Vector2 RailPosition(float y, float playerRadius)
    {
        float clampedY = Mathf.Clamp(y, InnerMinY + playerRadius, InnerMaxY - playerRadius);
        return new Vector2(RailX, clampedY);
    }

    /// <summary>Ponto no campo, logo à direita do parapeito, onde o jogador reaparece ao sair.</summary>
    public float ExitX(float playerRadius)
    {
        return Right + playerRadius + exitGap;
    }

    void OnDrawGizmos()
    {
        Vector3 c = transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(c, new Vector3(size.x, size.y, 0f));

        // Trilho
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(RailX, InnerMinY, 0f), new Vector3(RailX, InnerMaxY, 0f));

        // Parapeito
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(Right, Bottom, 0f), new Vector3(Right, Top, 0f));
    }
}
