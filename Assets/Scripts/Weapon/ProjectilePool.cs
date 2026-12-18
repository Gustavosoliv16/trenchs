using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Passo 4 da spec: pool genérico de objetos reutilizáveis (Req 4.3).
/// Mantém um conjunto de projéteis inativos e aloca novos conforme necessário.
/// </summary>
public class ProjectilePool : MonoBehaviour
{
    [SerializeField] Projectile projectilePrefab;
    [SerializeField, Min(5)] int initialCapacity = 20;
    
    Queue<Projectile> available = new Queue<Projectile>();
    
    void Awake()
    {
        // Pré-alocar projéteis
        for (int i = 0; i < initialCapacity; i++)
        {
            var proj = Instantiate(projectilePrefab, transform);
            proj.gameObject.SetActive(false);
            available.Enqueue(proj);
        }
    }
    
    /// <summary>Pega um projétil da pool (ou aloca um novo se necessário).</summary>
    public Projectile Get()
    {
        Projectile proj;
        
        if (available.Count > 0)
        {
            proj = available.Dequeue();
        }
        else
        {
            proj = Instantiate(projectilePrefab, transform);
        }
        
        proj.gameObject.SetActive(true);
        return proj;
    }
    
    /// <summary>Devolve um projétil à pool.</summary>
    public void Return(Projectile proj)
    {
        proj.gameObject.SetActive(false);
        available.Enqueue(proj);
    }
}
