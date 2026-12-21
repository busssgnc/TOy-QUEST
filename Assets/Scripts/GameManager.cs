using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Transform finishPoint;
    public float finishRadius = 2f;

    public string gameName = "TOY QUEST";
    public float rainbowSpeed = 0.5f;

    Transform player;
    bool started;
    bool ended;
    bool won;

    void Awake()
    {
        instance = this;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void StartGame()
    {
        started = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (!started || ended || finishPoint == null) return;

        if (Vector3.Distance(player.position, finishPoint.position) < finishRadius)
        {
            Win();
        }
    }

    public void GameOver() { End(false); }
    public void Win() { End(true); }

    void End(bool win)
    {
        if (ended) return;

        ended = true;
        won = win;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    string RainbowText(string text)
    {
        string result = "";
        for (int i = 0; i < text.Length; i++)
        {
            float hue = Mathf.Repeat(i * 0.1f + Time.unscaledTime * rainbowSpeed, 1f);
            Color c = Color.HSVToRGB(hue, 0.8f, 1f);
            result += "<color=#" + ColorUtility.ToHtmlStringRGB(c) + ">" + text[i] + "</color>";
        }
        return result;
    }

    void OnGUI()
    {
        if (!started)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.7f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle menuTitle = new GUIStyle(GUI.skin.label);
            menuTitle.fontSize = 80;
            menuTitle.fontStyle = FontStyle.Bold;
            menuTitle.alignment = TextAnchor.MiddleCenter;
            menuTitle.richText = true;
            GUI.Label(new Rect(0, Screen.height / 2f - 150, Screen.width, 120), RainbowText(gameName), menuTitle);

            GUIStyle playButton = new GUIStyle(GUI.skin.button);
            playButton.fontSize = 28;
            if (GUI.Button(new Rect(Screen.width / 2f - 110, Screen.height / 2f, 220, 60), "Play", playButton))
            {
                StartGame();
            }
            if (GUI.Button(new Rect(Screen.width / 2f - 110, Screen.height / 2f + 80, 220, 60), "Quit", playButton))
            {
                QuitGame();
            }
            return;
        }

        if (!ended) return;

        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 60;
        title.alignment = TextAnchor.MiddleCenter;
        title.normal.textColor = won ? Color.green : Color.red;
        GUI.Label(new Rect(0, Screen.height / 2f - 120, Screen.width, 100), won ? "YOU WIN!" : "GAME OVER", title);

        GUIStyle button = new GUIStyle(GUI.skin.button);
        button.fontSize = 28;
        if (GUI.Button(new Rect(Screen.width / 2f - 110, Screen.height / 2f, 220, 60), "Restart", button))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (GUI.Button(new Rect(Screen.width / 2f - 110, Screen.height / 2f + 80, 220, 60), "Quit", button))
        {
            QuitGame();
        }
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDrawGizmosSelected()
    {
        if (finishPoint == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(finishPoint.position, finishRadius);
    }
}