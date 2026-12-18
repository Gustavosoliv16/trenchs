using UnityEngine;
using System.Collections;

/// <summary>
/// Passo 9: Fase de transição (Req 14.1-14.4)
/// Toca apito, muda câmera para follow mode
/// </summary>
public class TransitionPhaseBlock : PhaseBlock
{
    [Header("Transition Configuration")]
    [SerializeField] AudioClip whistleSound;
    [SerializeField] Camera mainCamera;
    [SerializeField] float transitionDuration = 2f;
    
    bool isComplete;
    AudioSource audioSource;
    
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    public override void Enter()
    {
        AudioManager.Instance.PlayWhistle();
        isComplete = false;
        
        if (mainCamera == null)
            mainCamera = Camera.main;
        
        StartCoroutine(TransitionSequence());
    }
    
    public override void Exit()
    {
        // Nothing to cleanup
    }
    
    public override bool IsComplete()
    {
        return isComplete;
    }
    
    IEnumerator TransitionSequence()
    {
        // Play whistle sound (Req 14.1, 20.7)
        if (whistleSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(whistleSound);
            Debug.Log("Whistle sound played!");
        }
        
        // Wait for transition duration
        yield return new WaitForSeconds(transitionDuration);
        
        // Switch camera to follow mode (Req 14.2, 18.4)
        if (mainCamera != null)
        {
            CameraFollowPlayer followScript = mainCamera.GetComponent<CameraFollowPlayer>();
            if (followScript == null)
            {
                followScript = mainCamera.gameObject.AddComponent<CameraFollowPlayer>();
            }
            
            followScript.enabled = true;
            
            // Disable fixed camera if present
            FixedFieldCamera fixedCam = mainCamera.GetComponent<FixedFieldCamera>();
            if (fixedCam != null)
                fixedCam.enabled = false;
            
            Debug.Log("Camera switched to follow mode");
        }
        
        isComplete = true;
    }
}
