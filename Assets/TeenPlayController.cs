using UnityEngine;

public class TeenPlayController : MonoBehaviour
{
    public PetStats petStats;
    public EvolutionUIManager ui;

    public int pettingHappiness = 15;
    public int outsideHappiness = 25;
    public int outsideEnergyCost = 10;

    public void Petting()
    {
        petStats.AddHappiness(pettingHappiness);
        ui.HideAllDetailPanels();
    }

    public void PlayOutside()
    {
        petStats.AddHappiness(outsideHappiness);
        petStats.AddEnergy(-outsideEnergyCost);
        ui.HideAllDetailPanels();
    }
}


