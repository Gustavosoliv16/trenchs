using UnityEngine;
using System;

/// <summary>
/// Passo 4 da spec: sistema genérico de vida e dano (Req 6.1-6.5).
/// Usado tanto pelo jogador quanto por inimigos. Reutilizável em qualquer entidade.
/// Eventos disparam quando recebe dano ou morre.
/// </summary>
public class HealthComponent : MonoBehaviour
{
    int currentHealth;
    int maxHealth;
    bool invulnerable;
    
    public event Action<int> OnDamageTaken;
    public event Action OnDeath;
    
    /// <summary>Vida atual (read-only).</summary>
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    
    /// <summary>Inicializa com vida máxima (spec 6.1).</summary>
    public void Initialize(int max)
    {
        maxHealth = max;
        currentHealth = maxHealth;
        invulnerable = false;
    }
    
    /// <summary>Recebe dano (spec 6.2, 6.3). Invulnerabilidade previne dano.</summary>
    public void TakeDamage(int amount)
    {
        if (invulnerable || amount <= 0) return;
        
        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnDamageTaken?.Invoke(amount);
        
        // Spec 6.4: verificar morte
        if (currentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }
    
    /// <summary>Ativa/desativa invulnerabilidade (iframes, spec 5.5, 6.3).</summary>
    public void SetInvulnerable(bool value)
    {
        invulnerable = value;
    }
    
    public bool IsInvulnerable => invulnerable;
}
