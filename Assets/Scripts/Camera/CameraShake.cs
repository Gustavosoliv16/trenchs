using System.Collections;
using UnityEngine;

/// <summary>
/// Passo 11 (Req 20.2, 20.3): Camera shake leve ao atirar e ao tomar dano.
/// </summary>
public class CameraShake : MonoBehaviour
{
    static CameraShake instance;
    Coroutine shakeRoutine;
    Vector3 currentOffset;

    public static void Shake(float intensity = 0.08f, float duration = 0.08f)
    {
        if (instance == null)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            instance = cam.GetComponent<CameraShake>();
            if (instance == null)
                instance = cam.gameObject.AddComponent<CameraShake>();
        }

        instance.TriggerShake(intensity, duration);
    }

    void TriggerShake(float intensity, float duration)
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            transform.position -= currentOffset;
            currentOffset = Vector3.zero;
        }
        shakeRoutine = StartCoroutine(ShakeCoroutine(intensity, duration));
    }

    IEnumerator ShakeCoroutine(float intensity, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            transform.position -= currentOffset;
            currentOffset = new Vector3(
                Random.Range(-1f, 1f) * intensity,
                Random.Range(-1f, 1f) * intensity,
                0f
            );
            transform.position += currentOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position -= currentOffset;
        currentOffset = Vector3.zero;
        shakeRoutine = null;
    }
}
