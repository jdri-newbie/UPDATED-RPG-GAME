using UnityEngine;

public class GameController : MonoBehaviour
{
    // ================= SAVE =================

    public static void SaveLevel()
    {
        PlayerPrefs.SetInt("level", LevelController.level);
    }

    public static void SaveCrystals()
    {
        PlayerPrefs.SetInt("crystals", Corn.singleton.crystals);
    }

    public static void SaveHealthGrade()
    {
        PlayerPrefs.SetInt("healthGrade", UpgradController.healthGrade);
    }

    public static void SaveDamageGrade()
    {
        PlayerPrefs.SetInt("damageGrade", UpgradController.damageGrade);
    }

    public static void SaveFireRateGrade()
    {
        PlayerPrefs.SetInt("fireRateGrade", UpgradController.fireRateGrade);
    }

    // ================= CLEAR =================

    public void ClearSave()
    {
        ClearLevel();
        ClearCrystals();
        ClearHealthGrade();
        ClearDamageGrade();
        ClearFireRateGrade();

        PlayerPrefs.Save();

        Debug.Log("Save Cleared!");
    }

    public static void ClearLevel()
    {
        PlayerPrefs.SetInt("level", 1);
    }

    public static void ClearCrystals()
    {
        PlayerPrefs.SetInt("crystals", 0);
    }

    public static void ClearHealthGrade()
    {
        PlayerPrefs.SetInt("healthGrade", 0);
    }

    public static void ClearDamageGrade()
    {
        PlayerPrefs.SetInt("damageGrade", 0);
    }

    public static void ClearFireRateGrade()
    {
        PlayerPrefs.SetInt("fireRateGrade", 0);
    }
}
