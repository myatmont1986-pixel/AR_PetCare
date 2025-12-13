using UnityEngine;

public class TeenCleanController : MonoBehaviour
{
    public PetStats petStats;
    public EvolutionUIManager ui;

    public int warmGain = 20;
    public int coldGain = 10;

    public void WarmWater()
    {
        petStats.AddCleanliness(warmGain);
        ui.HideAllDetailPanels();
    }

    public void ColdWater()
    {
        petStats.AddCleanliness(coldGain);
        ui.HideAllDetailPanels();
    }
}



