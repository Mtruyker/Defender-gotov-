using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Класс для отображения количества кристаллов в пользовательском интерфейсе.
/// </summary>
public class CrystalUI : MonoBehaviour
{
    [Tooltip("Ссылка на текстовый компонент для вывода количества кристаллов")]
    public Text crystalText;

    /// <summary>
    /// Каждый кадр обновляем текст, отображая актуальное количество кристаллов из Corn.singleton.
    /// </summary>
    private void Update()
    {
        crystalText.text = Corn.singleton.crystals.ToString();
    }
}
