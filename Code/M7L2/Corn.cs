using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Класс, представляющий защищаемую базу (кукурузу).
/// Хранит состояние здоровья базы и количество кристаллов игрока.
/// </summary>
public class Corn : MonoBehaviour
{
    /// <summary>
    /// Статическая ссылка для быстрого доступа к объекту из других скриптов.
    /// </summary>
    public static Corn singleton;

    [Tooltip("Текущее здоровье базы")]
    public int health;
    [Tooltip("Текущее количество кристаллов игрока")]
    public int crystals;

    [Tooltip("Начальное максимальное здоровье базы")]
    public int initHealth;
    [Tooltip("Бонус к здоровью за каждый уровень улучшения")]
    public int healthPerUpgrade;

    /// <summary>
    /// Инициализация синглтона и загрузка данных при запуске игры.
    /// </summary>
    private void Awake()
    {
        singleton = this;
        
        // Загружаем сохраненное количество кристаллов
        crystals = PlayerPrefs.GetInt("crystals", 0);
        
        // Рассчитываем итоговое здоровье с учетом уровня улучшения из PlayerPrefs
        int healthBonus = healthPerUpgrade * PlayerPrefs.GetInt("healthGrade", 0);
        health = initHealth + healthBonus;
    }

    /// <summary>
    /// Метод для получения урона базой. Вызывается врагами.
    /// </summary>
    public void TakeDamage()
    {
        if(health > 0)
        {
            health -= 1;
        }
    }

    /// <summary>
    /// Применяет бонус к текущему здоровью при покупке улучшения.
    /// </summary>
    public void ApplyHealthUpgrade()
    {
        health += healthPerUpgrade;
    }

    /// <summary>
    /// Добавляет кристаллы в кошелек игрока и сохраняет результат.
    /// </summary>
    /// <param name="newCrystals">Количество добавляемых кристаллов.</param>
    public void AddCrystals(int newCrystals)
    {
        crystals += newCrystals;
        GameController.SaveCrystals();
    }

    /// <summary>
    /// Списывает кристаллы при покупках и сохраняет результат.
    /// </summary>
    /// <param name="soldCrystals">Количество списываемых кристаллов.</param>
    public void DecCrystals(int soldCrystals)
    {
        crystals -= soldCrystals;
        GameController.SaveCrystals();
    }
}
