using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Класс, описывающий поведение врага.
/// Враг движется к цели (кукурузе), атакует её и может быть уничтожен игроком.
/// </summary>
public class Enemy : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    
    [Tooltip("Текущее здоровье врага")]
    public int health;
    [Tooltip("Базовая скорость перемещения врага")]
    public float speed = 1f;
    [Tooltip("X-координата цели, до которой идет враг")]
    float borderPosX;
    [Tooltip("Компонент аниматора для управления анимациями")]
    public Animator animator;
    [Tooltip("Интервал между атаками в секундах")]
    public float shootInterval = 1f;
    [Tooltip("Таймер перезарядки атаки")]
    public float shootTimer = 0f;

    [Tooltip("Прирост скорости врага за каждый пройденный уровень")]
    public float speedPerLevel = 0.2f;

    [Tooltip("Количество кристаллов, получаемых игроком за убийство этого врага")]
    public int price;

    /// <summary>
    /// Инициализация параметров врага при его появлении.
    /// </summary>
    private void Start()
    {
        // Увеличиваем скорость в зависимости от текущего уровня
        speed += speedPerLevel * LevelController.level;

        // Запоминаем позицию цели (кукурузы), к которой нужно идти
        borderPosX = Corn.singleton.transform.position.x;
    }

    /// <summary>
    /// Логика движения и атаки врага каждый кадр.
    /// </summary>
    private void Update()
    {
        // Уменьшаем таймер перезарядки атаки
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }

        float enemyPosX = transform.position.x;

        // Если враг еще не дошел до цели
        if (enemyPosX > borderPosX)
        {
            // Включаем анимацию ходьбы и двигаемся влево
            animator.SetBool(IsMoving, true);
            transform.position += -transform.right * (speed * Time.deltaTime);
        }
        else
        {
            // Останавливаемся и атакуем, если перезарядка завершена
            animator.SetBool(IsMoving, false);

            if (shootTimer <= 0)
            {
                Attack();
                shootTimer = shootInterval;
            }
        }
    }

    /// <summary>
    /// Получение урона врагом.
    /// </summary>
    /// <param name="damage">Количество получаемого урона.</param>
    public void TakeDamage(int damage)
    {
        health -= damage;

        // Если здоровье закончилось, враг погибает
        if (health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Нанесение урона цели (кукурузе).
    /// </summary>
    public void Attack()
    {
        Corn.singleton.TakeDamage();
    }

    /// <summary>
    /// Логика смерти врага: начисление награды и уничтожение объекта.
    /// </summary>
    public void Die()
    {
        // Начисляем игроку кристаллы через синглтон кукурузы
        Corn.singleton.AddCrystals(price);
        // Удаляем объект врага со сцены
        Destroy(gameObject);
    }
}
