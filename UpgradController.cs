using UnityEngine;
using UnityEngine.UI;

public class UpgradController : MonoBehaviour
{
    // HEALTH
    public int healthGradePrice = 5;
    public static int healthGrade;

    // DAMAGE
    public int damageGradePrice = 5;
    public static int damageGrade;

    // FIRE RATE
    public int fireRateGradePrice = 5;
    public static int fireRateGrade;

    // UI TEXTS
    public Text healthPriceText;
    public Text damagePriceText;
    public Text fireRatePriceText;

    private void Awake()
    {
        healthGrade = PlayerPrefs.GetInt("healthGrade", 0);
        damageGrade = PlayerPrefs.GetInt("damageGrade", 0);
        fireRateGrade = PlayerPrefs.GetInt("fireRateGrade", 0);
    }

    private void Update()
    {
        healthPriceText.text = healthGradePrice.ToString();
        damagePriceText.text = damageGradePrice.ToString();
        fireRatePriceText.text = fireRateGradePrice.ToString();
    }

    // ================= HEALTH =================

    public void OnClickUpgradeHealth()
    {
        if (Corn.singleton.crystals >= healthGradePrice)
        {
            healthGrade++;

            PlayerPrefs.SetInt("healthGrade", healthGrade);

            Corn.singleton.health += Corn.singleton.healthPerUpgrade;

            Corn.singleton.DecCrystals(healthGradePrice);

            PlayerPrefs.Save();

            Debug.Log("Health upgraded!");
        }
    }

    // ================= DAMAGE =================

    public void OnClickUpgradeDamage()
    {
        if (Corn.singleton.crystals >= damageGradePrice)
        {
            damageGrade++;

            PlayerPrefs.SetInt("damageGrade", damageGrade);

            Corn.singleton.DecCrystals(damageGradePrice);

            PlayerPrefs.Save();

            Debug.Log("Damage upgraded!");
        }
    }

    // ================= FIRE RATE =================

    public void OnClickUpgradeFireRate()
    {
        if (Corn.singleton.crystals >= fireRateGradePrice)
        {
            fireRateGrade++;

            PlayerPrefs.SetInt("fireRateGrade", fireRateGrade);

            Corn.singleton.DecCrystals(fireRateGradePrice);

            PlayerPrefs.Save();

            Debug.Log("Fire rate upgraded!");
        }
    }
}