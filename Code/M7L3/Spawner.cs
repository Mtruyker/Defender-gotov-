using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Класс, отвечающий за появление (спавн) врагов на уровне.
/// Враги появляются через случайные промежутки времени в заданном диапазоне высот.
/// </summary>
public class Spawner : MonoBehaviour
{
    [Tooltip("Префаб врага для создания")]
    public Enemy enemyPrefab;
    
    [Header("Границы появления")]
    [Tooltip("Верхняя граница зоны спавна")]
    public Transform topBorder;
    [Tooltip("Нижняя граница зоны спавна")]
    public Transform bottomBorder;

    [Header("Настройки времени")]
    [Tooltip("Максимальный интервал между появлениями врагов")]
    public float spawnIntervalMax = 3.5f;
    [Tooltip("Минимальный интервал между появлениями врагов")]
    public float spawnIntervalMin = 1f;

    [Tooltip("Таймер до следующего появления врага")]
    public float spawnTimer = 0f;

    [Tooltip("Количество врагов, которое должно появиться на текущем уровне")]
    public int spawnCounter;

    [Tooltip("Сколько дополнительных врагов добавляется за каждый уровень")]
    public int spawnAddPerLevel = 2;

    /// <summary>
    /// Инициализация количества врагов в зависимости от уровня.
    /// </summary>
    private void Start()
    {
        // Увеличиваем общее количество врагов для спавна согласно номеру уровня
        spawnCounter += spawnAddPerLevel * LevelController.level;
    }

    /// <summary>
    /// Логика отсчета таймера и запуска спавна каждый кадр.
    /// </summary>
    void Update()
    {
        // Проверяем, что игра активна (не закончена и не на паузе)
        if(LevelController.finished == false && LevelController.paused == false)
        {
            if (spawnTimer > 0)
            {
                // Уменьшаем таймер
                spawnTimer -= Time.deltaTime;
            }
            else if (spawnCounter > 0)
            {
                // Если таймер вышел и лимит врагов не исчерпан — создаем врага
                Spawn();
            }
        }
    }

    /// <summary>
    /// Метод создания врага в случайной позиции между верхней и нижней границами.
    /// </summary>
    public void Spawn() 
    {
        // Уменьшаем счетчик оставшихся врагов
        spawnCounter--;

        // Задаем случайное время до следующего спавна
        spawnTimer = Random.Range(spawnIntervalMin, spawnIntervalMax);

        // Рассчитываем случайную позицию по вертикали (Y)
        Vector2 randomPosition = new Vector2(
            this.transform.position.x, 
            Random.Range(topBorder.position.y, bottomBorder.position.y)
        );

        // Создаем врага на сцене
        Instantiate(enemyPrefab, randomPosition, Quaternion.identity);
    }
}
