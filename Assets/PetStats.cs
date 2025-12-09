using UnityEngine;
using TMPro;

public class PetStats : MonoBehaviour
{
    [Header("Pet Stats (0 - 100)")]
    public int hunger = 50;
    public int cleanliness = 50;
    public int happiness = 50;

    [Header("UI Text References")]
    public TMP_Text hungerText;
    public TMP_Text cleanlinessText;
    public TMP_Text happinessText;

    // Call this after any stat is updated
    public void UpdateUI()
    {
        if (hungerText != null)
            hungerText.text = "Hunger : " + hunger;

        if (cleanlinessText != null)
            cleanlinessText.text = "Cleanliness : " + cleanliness;

        if (happinessText != null)
            happinessText.text = "Happiness : " + happiness;

        Debug.Log("UI Updated");
    }

    private void Start()
    {
        UpdateUI(); // Show initial values
    }
}
