using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Passo 9: GameManager singleton (Req 16.1-16.3, 20.1)
/// Gerencia estado global do jogo, derrota/vitória e restart
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("References")]
    [SerializeField] PlayerController player;
    [SerializeField] PhaseController phaseController;
    
    [Header("UI")]
    [SerializeField] GameObject defeatUI;
    [SerializeField] GameObject victoryUI;
    
    public PlayerController Player => player;
    public PhaseController PhaseController => phaseController;
    public bool IsGameEnded => gameEnded;
    
    bool gameEnded;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }
    
    void Start()
    {
        if (player != null)
        {
            HealthComponent playerHealth = player.GetComponent<HealthComponent>();
            if (playerHealth != null)
            {
                playerHealth.OnDeath += HandlePlayerDeath;
            }
        }
        
        if (defeatUI != null) defeatUI.SetActive(false);
        if (victoryUI != null) victoryUI.SetActive(false);
    }
    
    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    
    public void HandlePlayerDeath()
    {
        if (gameEnded) return;
        
        gameEnded = true;
        Time.timeScale = 0f;
        
        if (defeatUI != null)
            defeatUI.SetActive(true);
        
        Debug.Log("Player defeated!");
    }
    
    public void HandleVictory()
    {
        if (gameEnded) return;
        
        gameEnded = true;
        Time.timeScale = 0f;
        
        if (victoryUI != null)
            victoryUI.SetActive(true);
        
        Debug.Log("Victory!");
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    /// <summary>
    /// Hitstop effect (Req 20.1)
    /// </summary>
    public void ApplyHitstop(float duration = 0.05f)
    {
        if (!gameEnded)
            StartCoroutine(HitstopCoroutine(duration));
    }
    
    System.Collections.IEnumerator HitstopCoroutine(float duration)
    {
        float original = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        
        if (!gameEnded)
            Time.timeScale = original;
    }
}
