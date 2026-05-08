using UnityEngine;
using UnityEngine.UI;

public class UpgradeController : MonoBehaviour
{
    public int healthGradePrice;
    public int damageGradePrice = 15;
    public int arrowCountGradePrice = 25;

    public static int healthGrade;
    public static int damageGrade;
    public static int arrowCountGrade;

    public Text healthGradePriceText;
    public Text damageGradePriceText;
    public Text arrowCountGradePriceText;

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

    public void OnClickUpgradeHealth()
    {
        if(Corn.singleton.crystals >= healthGradePrice)
        {
            healthGrade = PlayerPrefs.GetInt("healthGrade", 0);
            healthGrade += 1;
            GameController.SaveHealthGrade();
            Corn.singleton.ApplyHealthUpgrade();
            Corn.singleton.DecCrystals(healthGradePrice);
        }
    }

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
