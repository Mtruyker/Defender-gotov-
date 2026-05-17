using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Класс для отображения текущего здоровья базы в пользовательском интерфейсе.
/// </summary>
public class HealthUI : MonoBehaviour
{
    [Tooltip("Ссылка на текстовый компонент для вывода здоровья")]
    public Text healthText;

    /// <summary>
    /// Каждый кадр обновляем текст, отображая текущее здоровье из Corn.singleton.
    /// </summary>
    private void Update()
    {
        healthText.text = Corn.singleton.health.ToString();
    }
}
