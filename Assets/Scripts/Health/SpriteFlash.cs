using System.Collections;
using UnityEngine;

/// <summary>
/// Passo 11 (Req 20.4, 20.5): Flash branco no SpriteRenderer quando o objeto toma dano.
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class SpriteFlash : MonoBehaviour
{
    [SerializeField] float flashDuration = 0.08f;
    [SerializeField] Color flashColor = Color.white;

    SpriteRenderer spriteRenderer;
    HealthComponent health;
    Color originalColor;
    Coroutine flashRoutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<HealthComponent>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void OnEnable()
    {
        if (health != null)
            health.OnDamageTaken += HandleDamageTaken;
    }

    void OnDisable()
    {
        if (health != null)
            health.OnDamageTaken -= HandleDamageTaken;
    }

    void HandleDamageTaken(int _)
    {
        if (spriteRenderer == null) return;
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashCoroutine());
    }

    IEnumerator FlashCoroutine()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
        flashRoutine = null;
    }
}
