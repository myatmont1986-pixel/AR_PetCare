using UnityEngine;

public class AdultCleanController : MonoBehaviour
{
    public PetStats petStats;
    public EvolutionUIManager ui;

    public int premiumCleanGain = 25;
    public int quickCleanGain = 10;

    public int dirtyThreshold = 30;
    public int dirtyHealthPenalty = 10;

    public void PremiumClean()
    {
        petStats.AddCleanliness(premiumCleanGain);
        ui.HideAllDetailPanels();
    }

    public void QuickClean()
    {
        petStats.AddCleanliness(quickCleanGain);

        // health penalty if still too dirty
        if (petStats.Cleanliness < dirtyThreshold)
            petStats.AddHealth(-dirtyHealthPenalty);

        ui.HideAllDetailPanels();
    }
}
