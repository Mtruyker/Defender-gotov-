using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    public int health;
    public float speed = 1f;
    float borderPosX;
    public Animator animator;
    public float shootInterval = 1f;
    public float shootTimer = 0f;

    public float speedPerLevel = 0.2f;

    public int price;

    private void Start()
    {
        speed += speedPerLevel * LevelController.level;

        borderPosX = Corn.singleton.transform.position.x;
    }

    private void Update()
    {
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }

        float enemyPosX = transform.position.x;

        if (enemyPosX > borderPosX)
        {
            animator.SetBool(IsMoving, true);
            transform.position += -transform.right * (speed * Time.deltaTime);

        }
        else
        {
            animator.SetBool(IsMoving, false);

            if (shootTimer <= 0)
            {
                Attack();
                shootTimer = shootInterval;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    public void Attack()
    {
        Corn.singleton.TakeDamage();
    }

    public void Die()
    {
        Corn.singleton.AddCrystals(price);
        Destroy(gameObject);
    }

}
