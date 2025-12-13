using UnityEngine;

public class AdultFeedController : MonoBehaviour
{
    public PetStats petStats;
    public EvolutionUIManager ui;

    public int healthyEnergy = 10;
    public int healthyHealth = 10;

    public int junkEnergy = 15;
    public int junkHealthDrop = 20;

    public void HealthyFood()
    {
        petStats.AddEnergy(healthyEnergy);
        petStats.AddHealth(healthyHealth);
        ui.HideAllDetailPanels();
    }

    public void JunkFood()
    {
        petStats.AddEnergy(junkEnergy);
        petStats.AddHealth(-junkHealthDrop);
        ui.HideAllDetailPanels();
    }
}





