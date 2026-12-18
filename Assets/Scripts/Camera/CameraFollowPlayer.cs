using UnityEngine;

/// <summary>
/// Passo 9: Câmera que segue o player (Req 14.2, 15.3, 18.2-18.4)
/// </summary>
public class CameraFollowPlayer : MonoBehaviour
{
    [Header("Follow Settings")]
    [SerializeField] Transform target;
    [SerializeField] float smoothTime = 0.2f;
    [SerializeField] Vector3 offset = new Vector3(0f, 0f, -10f);
    
    [Header("Boundaries")]
    [SerializeField] bool useBoundaries = true;
    [SerializeField] float minX = -30f;
    [SerializeField] float maxX = 30f;
    [SerializeField] float minY = -5f;
    [SerializeField] float maxY = 5f;
    
    Vector3 velocity;
    
    void Start()
    {
        if (target == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
                target = player.transform;
        }
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        Vector3 desiredPosition = target.position + offset;
        
        // Apply boundaries
        if (useBoundaries)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        
        // Smooth follow
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );
    }
    
    public void SetBoundaries(float minXBound, float maxXBound, float minYBound, float maxYBound)
    {
        minX = minXBound;
        maxX = maxXBound;
        minY = minYBound;
        maxY = maxYBound;
        useBoundaries = true;
    }
}
