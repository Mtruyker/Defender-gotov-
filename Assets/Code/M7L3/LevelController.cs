using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelController : MonoBehaviour
{
    public Spawner spawner;

    public static bool finished = false;
    public static bool paused = false;

    public static int level = 1;

    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public GameObject pausePanel;

    private Font uiFont;

    private void Awake()
    {
        level = PlayerPrefs.GetInt("level", 1);
    }

    private void Start()
    {
        finished = false;
        SetupPauseUI();
        ResumeGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (paused)
        {
            return;
        }

        if(finished == false)
        {
            Check();
        }
    }

    public void Check()
    {
        if (spawner.spawnCounter <= 0)
        {
            Enemy[] enemies = FindObjectsOfType<Enemy>();

            if (enemies.Length <= 0)
            {
                Victory();
                return;
            }
        } 

        if(Corn.singleton.health <= 0)
        {
            Defeat();
        }

    }


    public void Victory()
    {
        finished = true;
        Time.timeScale = 0f;
        level += 1;
        victoryPanel.SetActive(true);
        GameController.SaveLevel();
    }

    public void Defeat()
    {
        finished = true;
        Time.timeScale = 0f;
        defeatPanel.SetActive(true);
    }

    public void TogglePause()
    {
        if (finished)
        {
            return;
        }

        if (paused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (finished)
        {
            return;
        }

        paused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        paused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void RestartLevel()
    {
        ResumeGame();
        int index = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(index);
    }

    public void LoadMenu()
    {
        ResumeGame();
        SceneManager.LoadScene("MainMenu");
    }

    private void SetupPauseUI()
    {
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (uiFont == null)
        {
            uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("GameCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        if (pausePanel == null)
        {
            pausePanel = CreatePausePanel(canvas.transform);
        }

        CreatePauseButton(canvas.transform);
    }

    private GameObject CreatePausePanel(Transform parent)
    {
        GameObject panel = new GameObject("PausePanel");
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image background = panel.AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.65f);

        CreateText(panel.transform, "PauseTitle", "PAUSE", new Vector2(0f, 95f), new Vector2(260f, 60f), 36);
        CreateButton(panel.transform, "ContinueButton", "Continue", new Vector2(0f, 25f), ResumeGame);
        CreateButton(panel.transform, "RestartButton", "Restart", new Vector2(0f, -45f), RestartLevel);
        CreateButton(panel.transform, "MenuButton", "Menu", new Vector2(0f, -115f), LoadMenu);

        panel.SetActive(false);
        return panel;
    }

    private void CreatePauseButton(Transform parent)
    {
        Button button = CreateButton(parent, "PauseButton", "II", new Vector2(-45f, -45f), TogglePause);
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.one;
        rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.one;
        rect.sizeDelta = new Vector2(70f, 55f);
    }

    private Button CreateButton(Transform parent, string name, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(220f, 52f);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.95f, 0.85f, 0.45f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        CreateText(buttonObject.transform, "Text", label, Vector2.zero, rect.sizeDelta, 22);
        return button;
    }

    private Text CreateText(Transform parent, string name, string label, Vector2 position, Vector2 size, int fontSize)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = textObject.AddComponent<Text>();
        text.text = label;
        text.font = uiFont;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        return text;
    }

}
