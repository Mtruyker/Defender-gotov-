using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Класс для отображения номера текущего уровня в пользовательском интерфейсе.
/// </summary>
public class LevelUI : MonoBehaviour
{
    [Tooltip("Ссылка на текстовый компонент для вывода номера уровня")]
    public Text levelText;

    /// <summary>
    /// Каждый кадр обновляем текст, отображая текущий уровень из LevelController.
    /// </summary>
    private void Update()
    {
        levelText.text = LevelController.level.ToString();
    }
}
