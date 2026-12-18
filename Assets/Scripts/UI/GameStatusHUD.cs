using UnityEngine;

/// <summary>
/// HUD simples em tela para exibir HP do jogador, fase atual e tela de Vitória/Derrota.
/// </summary>
public class GameStatusHUD : MonoBehaviour
{
    HealthComponent playerHealth;
    GUIStyle labelStyle;
    GUIStyle titleStyle;
    GUIStyle buttonStyle;

    void Start()
    {
        var player = FindFirstObjectByType<PlayerController>();
        if (player != null)
            playerHealth = player.GetComponent<HealthComponent>();
    }

    void EnsureStyles()
    {
        if (labelStyle != null) return;

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold
        };
        labelStyle.normal.textColor = Color.white;

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 42,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold
        };
    }

    void OnGUI()
    {
        EnsureStyles();

        if (playerHealth != null)
        {
            GUI.Label(new Rect(20, 20, 260, 35), $"HP: {playerHealth.CurrentHealth} / {playerHealth.MaxHealth}", labelStyle);
        }

        if (GameManager.Instance != null && GameManager.Instance.IsGameEnded)
        {
            bool defeated = playerHealth != null && playerHealth.CurrentHealth <= 0;
            titleStyle.normal.textColor = defeated ? Color.red : Color.green;
            string title = defeated ? "DERROTA!" : "VITÓRIA!";

            float w = 360f;
            float h = 160f;
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            GUI.Box(new Rect(x, y, w, h), "");
            GUI.Label(new Rect(x, y + 20, w, 60), title, titleStyle);

            if (GUI.Button(new Rect(x + 80, y + 95, w - 160, 45), "Reiniciar", buttonStyle))
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.RestartGame();
            }
        }
    }
}
