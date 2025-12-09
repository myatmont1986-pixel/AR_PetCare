using UnityEngine;

public class FeedController : MonoBehaviour
{
    public GameObject petObject;     // Cube or model
    public PetStats petStats;        // PetStatsObject
    public int feedAmount = 10;
    public int cleanAmount = 10;
    public int happinessAmount = 10;

    // FEED
    public void FeedPet()
    {
        if (petStats == null)
        {
            Debug.LogError("PetStats is missing!");
            return;
        }

        petStats.hunger += feedAmount;
        if (petStats.hunger > 100) petStats.hunger = 100;

        petStats.UpdateUI();
        Debug.Log("Pet fed!");
    }

    // CLEAN
    public void CleanPet()
    {
        if (petStats == null)
        {
            Debug.LogError("PetStats is missing!");
            return;
        }

        petStats.cleanliness += cleanAmount;
        if (petStats.cleanliness > 100) petStats.cleanliness = 100;

        petStats.UpdateUI();
        Debug.Log("Pet cleaned!");
    }

    // PLAY
    public void PlayWithPet()
    {
        if (petStats == null)
        {
            Debug.LogError("PetStats is missing!");
            return;
        }

        petStats.happiness += happinessAmount;
        if (petStats.happiness > 100) petStats.happiness = 100;

        petStats.UpdateUI();
        Debug.Log("Pet played!");
    }
}
