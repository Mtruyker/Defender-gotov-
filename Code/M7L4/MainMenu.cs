using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Класс управления главным меню игры.
/// Обрабатывает нажатия кнопок для начала игры и выхода.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("Имя сцены, которая будет загружена при нажатии кнопки Play")]
    public string sceneName;

    /// <summary>
    /// Метод, вызываемый при нажатии кнопки 'Играть'. Загружает игровую сцену.
    /// </summary>
    public void OnClickPlay()
    {
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Метод, вызываемый при нажатии кнопки 'Выход'. Закрывает приложение.
    /// </summary>
    public void OnClickExit()
    {
        Application.Quit();
    }
}
