using UnityEngine;

/// <summary>
/// Класс, отвечающий за поведение стрелы.
/// Стрела летит вперед, наносит урон врагам при столкновении и самоуничтожается через некоторое время.
/// </summary>
public class Arrow : MonoBehaviour
{
    [Tooltip("Скорость полета стрелы")]
    public float speed;
    [Tooltip("Базовый урон стрелы")]
    public int damage = 1;
    [Tooltip("Дополнительный урон за каждый уровень улучшения")]
    public int damagePerUpgrade = 1;

    /// <summary>
    /// При появлении стрелы устанавливаем таймер её уничтожения, чтобы она не летела вечно.
    /// </summary>
    void Start()
    {
        // Уничтожаем объект через 3 секунды после появления
        Destroy(gameObject, 3);
    }

    /// <summary>
    /// Каждый кадр перемещаем стрелу вперед в направлении её локальной оси Y (up).
    /// </summary>
    void Update()
    {
        transform.position += transform.up * (speed * Time.deltaTime);
    }

    /// <summary>
    /// Обработка столкновения стрелы с другими объектами.
    /// </summary>
    /// <param name="other">Коллайдер объекта, с которым произошло столкновение.</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Если объект не является врагом, игнорируем его
        if (!other.CompareTag("Enemy"))
        {
            return;
        }

        // Пытаемся получить компонент Enemy и нанести ему урон
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(GetDamage());
        }

        // Уничтожаем стрелу после попадания во врага
        Destroy(gameObject);
    }

    /// <summary>
    /// Вычисляет текущий урон стрелы с учетом улучшений, сохраненных в PlayerPrefs.
    /// </summary>
    /// <returns>Итоговое значение урона.</returns>
    private int GetDamage()
    {
        // Получаем уровень улучшения урона (по умолчанию 0)
        int damageGrade = PlayerPrefs.GetInt("damageGrade", 0);
        // Считаем итоговый урон: база + (прирост * уровень)
        return damage + damagePerUpgrade * damageGrade;
    }
}
