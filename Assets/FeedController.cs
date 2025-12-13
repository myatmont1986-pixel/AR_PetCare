using UnityEngine;

public class FeedController : MonoBehaviour
{
    public PetStats petStats;

    public int feedEnergyGain = 10;
    public int feedHappinessGain = 5;
    public int feedCleanlinessLoss = 5;

    public int cleanCleanlinessGain = 15;
    public int cleanHappinessGain = 2;

    public int playHappinessGain = 15;
    public int playEnergyCost = 5;

    public void BabyFeed()
    {
        petStats.AddEnergy(feedEnergyGain);
        petStats.AddHappiness(feedHappinessGain);
        petStats.AddCleanliness(-feedCleanlinessLoss);
    }

    public void BabyClean()
    {
        petStats.AddCleanliness(cleanCleanlinessGain);
        petStats.AddHappiness(cleanHappinessGain);
    }

    public void BabyPlay()
    {
        petStats.AddHappiness(playHappinessGain);
        petStats.AddEnergy(-playEnergyCost);
    }
}
