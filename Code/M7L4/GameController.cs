using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Класс, отвечающий за сохранение и сброс игрового прогресса.
/// Использует PlayerPrefs для хранения данных между сессиями.
/// </summary>
public class GameController : MonoBehaviour
{
    /// <summary>
    /// Полный сброс всего игрового прогресса.
    /// </summary>
    public void ClearSave()
    {
        ClearLevel();
        ClearCrystals();
        ClearHealthGrade();
        ClearDamageGrade();
        ClearArrowCountGrade();
    }

    /// <summary>
    /// Сохраняет текущий номер уровня.
    /// </summary>
    public static void SaveLevel()
    {
        PlayerPrefs.SetInt("level", LevelController.level);
    }

    /// <summary>
    /// Сохраняет текущее количество кристаллов.
    /// </summary>
    public static void SaveCrystals()
    {
        PlayerPrefs.SetInt("crystals", Corn.singleton.crystals);
    }

    /// <summary>
    /// Сохраняет уровень улучшения здоровья.
    /// </summary>
    public static void SaveHealthGrade()
    {
        PlayerPrefs.SetInt("healthGrade", UpgradeController.healthGrade);
    }

    /// <summary>
    /// Сохраняет уровень улучшения урона.
    /// </summary>
    public static void SaveDamageGrade()
    {
        PlayerPrefs.SetInt("damageGrade", UpgradeController.damageGrade);
    }

    /// <summary>
    /// Сохраняет уровень улучшения количества стрел.
    /// </summary>
    public static void SaveArrowCountGrade()
    {
        PlayerPrefs.SetInt("arrowCountGrade", UpgradeController.arrowCountGrade);
    }

    /// <summary>
    /// Сбрасывает прогресс уровней.
    /// </summary>
    public static void ClearLevel()
    {
        PlayerPrefs.SetInt("level", 1);
    }

    /// <summary>
    /// Обнуляет количество кристаллов.
    /// </summary>
    public static void ClearCrystals()
    {
        PlayerPrefs.SetInt("crystals", 0);
    }

    /// <summary>
    /// Сбрасывает улучшения здоровья.
    /// </summary>
    public static void ClearHealthGrade()
    {
        PlayerPrefs.SetInt("healthGrade", 0);
    }

    /// <summary>
    /// Сбрасывает улучшения урона.
    /// </summary>
    public static void ClearDamageGrade()
    {
        PlayerPrefs.SetInt("damageGrade", 0);
    }

    /// <summary>
    /// Сбрасывает улучшения количества стрел.
    /// </summary>
    public static void ClearArrowCountGrade()
    {
        PlayerPrefs.SetInt("arrowCountGrade", 0);
    }
}
