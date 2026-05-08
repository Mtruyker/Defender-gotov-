using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crossbow : MonoBehaviour
{
    public Arrow arrowPrefab;
    public float shootInterval = 0.75f;
    public float shootTimer = 0f;
    public int arrowCount = 1;
    public int arrowsPerUpgrade = 1;
    public float arrowSpreadAngle = 18f;
    public float arrowSpawnSpacing = 0.18f;

    void Update()
    {
        if (LevelController.paused || LevelController.finished)
        {
            return;
        }

        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }

        if (Input.GetMouseButton(0))
        {
            Vector2 mouseScreenPos = Input.mousePosition;
            Vector2 mouseScenePos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            Vector2 crossbowPos = transform.position;
            Vector2 wantedDirection = mouseScenePos - crossbowPos;
            Vector2 defaultDirection = Vector2.up;

            float angle = Vector2.SignedAngle(defaultDirection, wantedDirection);
            Vector3 newEuler = new Vector3(0, 0, angle);
            transform.localEulerAngles = newEuler;

            if (shootTimer <= 0)
            {
                Shoot();
                shootTimer = shootInterval;
            }
        }
    }

    private void Shoot()
    {
        int totalArrows = Mathf.Max(1, arrowCount + arrowsPerUpgrade * PlayerPrefs.GetInt("arrowCountGrade", 0));
        float startAngle = -arrowSpreadAngle * (totalArrows - 1) / 2f;
        float startOffset = -arrowSpawnSpacing * (totalArrows - 1) / 2f;

        for (int i = 0; i < totalArrows; i++)
        {
            float angleOffset = startAngle + arrowSpreadAngle * i;
            float positionOffset = startOffset + arrowSpawnSpacing * i;
            Vector3 spawnPosition = transform.position + transform.right * positionOffset;
            Quaternion arrowRotation = transform.rotation * Quaternion.Euler(0f, 0f, angleOffset);
            Instantiate(arrowPrefab, spawnPosition, arrowRotation);
        }
    }
}
