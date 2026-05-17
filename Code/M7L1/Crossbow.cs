using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Класс, управляющий арбалетом. 
/// Отвечает за поворот вслед за курсором мыши и стрельбу стрелами.
/// </summary>
public class Crossbow : MonoBehaviour
{
    [Tooltip("Префаб стрелы для создания при выстреле")]
    public Arrow arrowPrefab;
    [Tooltip("Интервал между выстрелами в секундах")]
    public float shootInterval = 0.75f;
    [Tooltip("Таймер для отслеживания готовности к следующему выстрелу")]
    public float shootTimer = 0f;
    [Tooltip("Базовое количество стрел за один выстрел")]
    public int arrowCount = 1;
    [Tooltip("Количество дополнительных стрел за каждый уровень улучшения")]
    public int arrowsPerUpgrade = 1;
    [Tooltip("Угол разброса между стрелами при стрельбе несколькими снарядами")]
    public float arrowSpreadAngle = 18f;
    [Tooltip("Расстояние между точками появления стрел")]
    public float arrowSpawnSpacing = 0.18f;

    /// <summary>
    /// Каждый кадр проверяем ввод пользователя и обновляем состояние арбалета.
    /// </summary>
    void Update()
    {
        // Если игра на паузе или уровень завершен, арбалет не активен
        if (LevelController.paused || LevelController.finished)
        {
            return;
        }

        // Уменьшаем таймер перезарядки
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }

        // Если зажата левая кнопка мыши (или касание экрана)
        if (Input.GetMouseButton(0))
        {
            // Поворачиваем арбалет в сторону курсора
            Vector2 mouseScreenPos = Input.mousePosition;
            Vector2 mouseScenePos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            Vector2 crossbowPos = transform.position;
            Vector2 wantedDirection = mouseScenePos - crossbowPos;
            Vector2 defaultDirection = Vector2.up;

            float angle = Vector2.SignedAngle(defaultDirection, wantedDirection);
            Vector3 newEuler = new Vector3(0, 0, angle);
            transform.localEulerAngles = newEuler;

            // Если перезарядка завершена, производим выстрел
            if (shootTimer <= 0)
            {
                Shoot();
                shootTimer = shootInterval;
            }
        }
    }

    /// <summary>
    /// Логика выстрела: расчет количества стрел и их создание с учетом разброса.
    /// </summary>
    private void Shoot()
    {
        // Рассчитываем общее кол-во стрел на основе улучшений из PlayerPrefs
        int totalArrows = Mathf.Max(1, arrowCount + arrowsPerUpgrade * PlayerPrefs.GetInt("arrowCountGrade", 0));
        
        // Начальный угол и смещение для веерной стрельбы
        float startAngle = -arrowSpreadAngle * (totalArrows - 1) / 2f;
        float startOffset = -arrowSpawnSpacing * (totalArrows - 1) / 2f;

        // Создаем каждую стрелу в цикле
        for (int i = 0; i < totalArrows; i++)
        {
            float angleOffset = startAngle + arrowSpreadAngle * i;
            float positionOffset = startOffset + arrowSpawnSpacing * i;
            
            // Рассчитываем позицию и поворот для текущей стрелы
            Vector3 spawnPosition = transform.position + transform.right * positionOffset;
            Quaternion arrowRotation = transform.rotation * Quaternion.Euler(0f, 0f, angleOffset);
            
            // Спавним стрелу
            Instantiate(arrowPrefab, spawnPosition, arrowRotation);
        }
    }
}
