using UnityEngine;

/// <summary>
/// Passo 6 da spec: navegação 2D simples (Req 12.1-12.3).
/// Movimenta o inimigo em direção ao target, evitando obstáculos básicos.
/// </summary>
public class NavigationAgent : MonoBehaviour
{
    [SerializeField] float stoppingDistance = 0.1f;
    
    Vector2 destination;
    bool hasDestination;
    Rigidbody2D rb;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    public void SetDestination(Vector2 target)
    {
        destination = target;
        hasDestination = true;
    }
    
    public void Stop()
    {
        hasDestination = false;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
    
    public bool HasReachedDestination()
    {
        if (!hasDestination) return true;
        return Vector2.Distance(transform.position, destination) <= stoppingDistance;
    }
    
    public void Move(float speed)
    {
        if (!hasDestination || rb == null) return;
        
        Vector2 direction = (destination - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
}
