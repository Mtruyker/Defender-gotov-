using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Класс, управляющий системой улучшений (апгрейдов) в игре.
/// Позволяет игроку тратить кристаллы на улучшение здоровья базы, урона стрел и их количества.
/// </summary>
public class UpgradeController : MonoBehaviour
{
    [Header("Цены улучшений")]
    [Tooltip("Стоимость одного улучшения здоровья")]
    public int healthGradePrice;
    [Tooltip("Стоимость одного улучшения урона")]
    public int damageGradePrice = 15;
    [Tooltip("Стоимость одного улучшения количества стрел")]
    public int arrowCountGradePrice = 25;

    /// <summary> Текущий уровень улучшения здоровья. </summary>
    public static int healthGrade;
    /// <summary> Текущий уровень улучшения урона. </summary>
    public static int damageGrade;
    /// <summary> Текущий уровень улучшения количества стрел. </summary>
    public static int arrowCountGrade;

    [Header("UI Тексты цен")]
    public Text healthGradePriceText;
    public Text damageGradePriceText;
    public Text arrowCountGradePriceText;

    /// <summary>
    /// Каждый кадр обновляем отображение цен в интерфейсе.
    /// </summary>
    private void Update()
    {
        if (healthGradePriceText != null)
        {
            healthGradePriceText.text = healthGradePrice.ToString();
        }

        if (damageGradePriceText != null)
        {
            damageGradePriceText.text = damageGradePrice.ToString();
        }

        if (arrowCountGradePriceText != null)
        {
            arrowCountGradePriceText.text = arrowCountGradePrice.ToString();
        }
    }

    /// <summary>
    /// Метод для покупки улучшения здоровья.
    /// </summary>
    public void OnClickUpgradeHealth()
    {
        // Проверяем, хватает ли у игрока кристаллов
        if(Corn.singleton.crystals >= healthGradePrice)
        {
            // Получаем текущий уровень из сохранений
            healthGrade = PlayerPrefs.GetInt("healthGrade", 0);
            healthGrade += 1;
            
            // Сохраняем новый уровень
            GameController.SaveHealthGrade();
            // Применяем бонус к здоровью базы
            Corn.singleton.ApplyHealthUpgrade();
            // Списываем кристаллы
            Corn.singleton.DecCrystals(healthGradePrice);
        }
    }

    /// <summary>
    /// Метод для покупки улучшения урона стрел.
    /// </summary>
    public void OnClickUpgradeDamage()
    {
        if(Corn.singleton.crystals >= damageGradePrice)
        {
            damageGrade = PlayerPrefs.GetInt("damageGrade", 0);
            damageGrade += 1;
            
            GameController.SaveDamageGrade();
            Corn.singleton.DecCrystals(damageGradePrice);
        }
    }

    /// <summary>
    /// Метод для покупки улучшения количества стрел за один выстрел.
    /// </summary>
    public void OnClickUpgradeArrowCount()
    {
        if(Corn.singleton.crystals >= arrowCountGradePrice)
        {
            arrowCountGrade = PlayerPrefs.GetInt("arrowCountGrade", 0);
            arrowCountGrade += 1;
            
            GameController.SaveArrowCountGrade();
            Corn.singleton.DecCrystals(arrowCountGradePrice);
        }
    }
}
