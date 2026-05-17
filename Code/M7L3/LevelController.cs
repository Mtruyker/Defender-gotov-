using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Основной контроллер игрового процесса на уровне.
/// Управляет состояниями победы, поражения, паузы и переходом между уровнями.
/// </summary>
public class LevelController : MonoBehaviour
{
    [Tooltip("Ссылка на спавнер врагов")]
    public Spawner spawner;

    /// <summary>
    /// Флаг завершения уровня (победа или поражение).
    /// </summary>
    public static bool finished = false;
    
    /// <summary>
    /// Флаг текущего состояния паузы.
    /// </summary>
    public static bool paused = false;

    /// <summary>
    /// Текущий уровень игры.
    /// </summary>
    public static int level = 1;

    [Header("UI Панели")]
    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public GameObject pausePanel;

    private Font uiFont;

    /// <summary>
    /// Загрузка номера текущего уровня при инициализации.
    /// </summary>
    private void Awake()
    {
        level = PlayerPrefs.GetInt("level", 1);
    }

    /// <summary>
    /// Сброс состояний при старте уровня.
    /// </summary>
    private void Start()
    {
        finished = false;
        SetupPauseUI();
        ResumeGame();
    }

    /// <summary>
    /// Отслеживание нажатия клавиш и проверка условий завершения игры каждый кадр.
    /// </summary>
    private void Update()
    {
        // Пауза по нажатию Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (paused)
        {
            return;
        }

        // Если уровень еще не закончен, проверяем условия победы/поражения
        if(finished == false)
        {
            Check();
        }
    }

    /// <summary>
    /// Проверка условий завершения уровня.
    /// </summary>
    public void Check()
    {
        // Если все враги заспавнены
        if (spawner.spawnCounter <= 0)
        {
            // Проверяем, остались ли живые враги на сцене
            Enemy[] enemies = FindObjectsOfType<Enemy>();

            if (enemies.Length <= 0)
            {
                Victory();
                return;
            }
        } 

        // Если здоровье базы закончилось — поражение
        if(Corn.singleton.health <= 0)
        {
            Defeat();
        }
    }

    /// <summary>
    /// Логика победы: остановка времени, переход на следующий уровень и сохранение.
    /// </summary>
    public void Victory()
    {
        finished = true;
        Time.timeScale = 0f; // Останавливаем игру
        level += 1; // Увеличиваем номер уровня
        victoryPanel.SetActive(true);
        GameController.SaveLevel();
    }

    /// <summary>
    /// Логика поражения: остановка времени и показ экрана проигрыша.
    /// </summary>
    public void Defeat()
    {
        finished = true;
        Time.timeScale = 0f;
        defeatPanel.SetActive(true);
    }

    /// <summary>
    /// Переключение состояния паузы.
    /// </summary>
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

    /// <summary>
    /// Установка игры на паузу.
    /// </summary>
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

    /// <summary>
    /// Продолжение игры после паузы.
    /// </summary>
    public void ResumeGame()
    {
        paused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    /// <summary>
    /// Перезагрузка текущего уровня.
    /// </summary>
    public void RestartLevel()
    {
        ResumeGame();
        int index = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(index);
    }

    /// <summary>
    /// Выход в главное меню.
    /// </summary>
    public void LoadMenu()
    {
        ResumeGame();
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Настройка интерфейса паузы (динамическое создание кнопок и панелей).
    /// </summary>
    private void SetupPauseUI()
    {
        // Ищем шрифт для UI
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (uiFont == null)
        {
            uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        // Ищем или создаем Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("GameCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        // Создаем панель паузы, если она не назначена
        if (pausePanel == null)
        {
            pausePanel = CreatePausePanel(canvas.transform);
        }

        // Создаем кнопку паузы на экране
        CreatePauseButton(canvas.transform);
    }

    /// <summary>
    /// Динамическое создание панели паузы с кнопками.
    /// </summary>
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

    /// <summary>
    /// Создание кнопки вызова паузы.
    /// </summary>
    private void CreatePauseButton(Transform parent)
    {
        Button button = CreateButton(parent, "PauseButton", "II", new Vector2(-45f, -45f), TogglePause);
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.one;
        rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.one;
        rect.sizeDelta = new Vector2(70f, 55f);
    }

    /// <summary>
    /// Вспомогательный метод для создания кнопки UI.
    /// </summary>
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

    /// <summary>
    /// Вспомогательный метод для создания текстового элемента UI.
    /// </summary>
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
