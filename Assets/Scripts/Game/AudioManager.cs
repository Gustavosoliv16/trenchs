using UnityEngine;

/// <summary>
/// Passo 11 (Req 14.1, 20.7): Gerenciador de áudio com sons placeholder procedurais.
/// </summary>
public class AudioManager : MonoBehaviour
{
    static AudioManager instance;
    AudioSource audioSource;

    AudioClip shootClip;
    AudioClip hitClip;
    AudioClip dodgeClip;
    AudioClip whistleClip;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("AudioManager");
                instance = go.AddComponent<AudioManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        shootClip = CreateToneClip("Shoot", 440f, 180f, 0.08f, true);
        hitClip = CreateToneClip("Hit", 160f, 80f, 0.07f, true);
        dodgeClip = CreateToneClip("Dodge", 280f, 520f, 0.12f, false);
        whistleClip = CreateToneClip("Whistle", 1200f, 1500f, 0.35f, false);
    }

    public void PlayShoot() => PlayClip(shootClip, 0.25f);
    public void PlayHit() => PlayClip(hitClip, 0.35f);
    public void PlayDodge() => PlayClip(dodgeClip, 0.25f);
    public void PlayWhistle() => PlayClip(whistleClip, 0.35f);

    void PlayClip(AudioClip clip, float volume)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip, volume);
    }

    static AudioClip CreateToneClip(string name, float startFreq, float endFreq, float duration, bool addNoise)
    {
        int sampleRate = 22050;
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            float env = 1f - t;
            float wave = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate));
            if (addNoise)
                wave = Mathf.Lerp(wave, Random.Range(-1f, 1f), 0.35f);
            samples[i] = wave * env * 0.5f;
        }

        AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
