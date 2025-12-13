using UnityEngine;
using TMPro;

public class PetStats : MonoBehaviour
{
    [Header("Stage")]
    public PetStage Stage = PetStage.Baby;

    [Header("Stats")]
    public int Energy = 30;
    public int Happiness = 50;
    public int Cleanliness = 50;
    public int Health = 50;

    [Header("Max Values")]
    public int BabyTeenMaxStat = 200;     // Baby & Teen cap
    public int AdultMaxStat = 300;         // Adult cap
    public int AdultMaxHealth = 100;       // Adult health cap

    [Header("UI (TMP Texts)")]
    public TextMeshProUGUI EnergyText;
    public TextMeshProUGUI HappinessText;
    public TextMeshProUGUI CleanlinessText;
    public TextMeshProUGUI HealthText;

    [Header("References")]
    public EvolutionUIManager uiManager;

    [Header("Final State")]
    public bool IsCompleted = false;

    void Start()
    {
        UpdateUI();
    }

    // =======================
    // Stat modifiers
    // =======================

    public void AddEnergy(int value)
    {
        Energy += value;
        ApplyClampAndRefresh();
    }

    public void AddHappiness(int value)
    {
        Happiness += value;
        ApplyClampAndRefresh();
    }

    public void AddCleanliness(int value)
    {
        Cleanliness += value;
        ApplyClampAndRefresh();
    }

    public void AddHealth(int value)
    {
        Health += value;
        ApplyClampAndRefresh();
    }

    // =======================
    // Core logic
    // =======================

    void ApplyClampAndRefresh()
    {
        ClampStats();
        UpdateUI();

        if (uiManager != null)
        {
            uiManager.CheckEvolution();

            if (CheckFinalComplete())
            {
                uiManager.ShowFinalPanel();
            }
        }
    }

    void ClampStats()
    {
        int statMax = (Stage == PetStage.Adult) ? AdultMaxStat : BabyTeenMaxStat;
        int healthMax = (Stage == PetStage.Adult) ? AdultMaxHealth : 50;

        Energy = Mathf.Clamp(Energy, 0, statMax);
        Happiness = Mathf.Clamp(Happiness, 0, statMax);
        Cleanliness = Mathf.Clamp(Cleanliness, 0, statMax);
        Health = Mathf.Clamp(Health, 0, healthMax);
    }

    // =======================
    // UI
    // =======================

    public void UpdateUI()
    {
        if (EnergyText) EnergyText.text = $"Energy: {Energy}";
        if (HappinessText) HappinessText.text = $"Happiness: {Happiness}";
        if (CleanlinessText) CleanlinessText.text = $"Cleanliness: {Cleanliness}";
        if (HealthText) HealthText.text = $"Health: {Health}";
    }

    // =======================
    // Final completion
    // =======================

    public bool CheckFinalComplete()
    {
        if (IsCompleted) return true;

        if (Stage == PetStage.Adult &&
            Energy >= AdultMaxStat &&
            Happiness >= AdultMaxStat &&
            Cleanliness >= AdultMaxStat &&
            Health >= AdultMaxHealth)
        {
            IsCompleted = true;
            return true;
        }

        return false;
    }
}

