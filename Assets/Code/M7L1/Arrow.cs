using UnityEngine;

public class Arrow : MonoBehaviour
{
   public float speed;
   public int damage = 1;
   public int damagePerUpgrade = 1;

    void Start()
    {
        Destroy(gameObject, 3);
    }

    void Update()
    {
        transform.position += transform.up * (speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
        {
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(GetDamage());
        }

        Destroy(gameObject);
    }

    private int GetDamage()
    {
        int damageGrade = PlayerPrefs.GetInt("damageGrade", 0);
        return damage + damagePerUpgrade * damageGrade;
    }
}
