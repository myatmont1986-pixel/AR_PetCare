using UnityEngine;

public class AdultPlayController : MonoBehaviour
{
    public PetStats petStats;
    public EvolutionUIManager ui;

    public int joggingHappy = 20;
    public int joggingEnergyCost = 10;

    public int fetchHappy = 15;
    public int fetchEnergyCost = 5;

    public void Jogging()
    {
        petStats.AddHappiness(joggingHappy);
        petStats.AddEnergy(-joggingEnergyCost);
        ui.HideAllDetailPanels();
    }

    public void Fetch()
    {
        petStats.AddHappiness(fetchHappy);
        petStats.AddEnergy(-fetchEnergyCost);
        ui.HideAllDetailPanels();
    }
}
