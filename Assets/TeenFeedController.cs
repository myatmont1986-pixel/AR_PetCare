using UnityEngine;

public class TeenFeedController : MonoBehaviour
{
    public PetStats petStats;
    public EvolutionUIManager ui;

    public int goodEnergy = 15;
    public int goodHappiness = 5;

    public int badEnergy = 20;
    public int badHappiness = 5;
    public int badCleanlinessLoss = 10;

    public void GoodFood()
    {
        petStats.AddEnergy(goodEnergy);
        petStats.AddHappiness(goodHappiness);
        ui.HideAllDetailPanels();
    }

    public void BadFood()
    {
        petStats.AddEnergy(badEnergy);
        petStats.AddHappiness(badHappiness);
        petStats.AddCleanliness(-badCleanlinessLoss);
        ui.HideAllDetailPanels();
    }
}
