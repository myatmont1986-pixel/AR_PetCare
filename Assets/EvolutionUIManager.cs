/*using UnityEngine;

public class EvolutionUIManager : MonoBehaviour
{
    [Header("References")]
    public PetStats petStats;

    [Header("Models")]
    public GameObject BabyModel;
    public GameObject TeenModel;
    public GameObject AdultModel;

    [Header("Stage Panels")]
    public GameObject BabyPanel;
    public GameObject TeenPanel;
    public GameObject AdultPanel;

    [Header("Teen Detail Panels")]
    public GameObject TeenFoodPanel;
    public GameObject TeenCleanPanel;
    public GameObject TeenPlayPanel;

    [Header("Adult Detail Panels")]
    public GameObject AdultFoodPanel;
    public GameObject AdultCleanPanel;
    public GameObject AdultPlayPanel;

    [Header("Final Panel")]
    public GameObject FinalPanel;


    void Start()
    {
        UpdateStageUI();
        HideAllDetailPanels();
    }

    public void CheckEvolution()
    {
        // Baby -> Teen when all reach 100
        if (petStats.Stage == PetStage.Baby &&
            petStats.Energy >= 100 &&
            petStats.Happiness >= 100 &&
            petStats.Cleanliness >= 100)
        {
            petStats.Stage = PetStage.Teen;
            UpdateStageUI();
        }

        // Teen -> Adult when all reach 200
        if (petStats.Stage == PetStage.Teen &&
            petStats.Energy >= 200 &&
            petStats.Happiness >= 200 &&
            petStats.Cleanliness >= 200)
        {
            petStats.Stage = PetStage.Adult;
            UpdateStageUI();
        }
    }

    public void UpdateStageUI()
    {
        // models off
        if (BabyModel) BabyModel.SetActive(false);
        if (TeenModel) TeenModel.SetActive(false);
        if (AdultModel) AdultModel.SetActive(false);

        // stage panels off
        if (BabyPanel) BabyPanel.SetActive(false);
        if (TeenPanel) TeenPanel.SetActive(false);
        if (AdultPanel) AdultPanel.SetActive(false);

        // enable correct stage
        if (petStats.Stage == PetStage.Baby)
        {
            if (BabyModel) BabyModel.SetActive(true);
            if (BabyPanel) BabyPanel.SetActive(true);
        }
        else if (petStats.Stage == PetStage.Teen)
        {
            if (TeenModel) TeenModel.SetActive(true);
            if (TeenPanel) TeenPanel.SetActive(true);
        }
        else
        {
            if (AdultModel) AdultModel.SetActive(true);
            if (AdultPanel) AdultPanel.SetActive(true);
        }

        HideAllDetailPanels();
    }

    public void HideAllDetailPanels()
    {
        if (TeenFoodPanel) TeenFoodPanel.SetActive(false);
        if (TeenCleanPanel) TeenCleanPanel.SetActive(false);
        if (TeenPlayPanel) TeenPlayPanel.SetActive(false);

        if (AdultFoodPanel) AdultFoodPanel.SetActive(false);
        if (AdultCleanPanel) AdultCleanPanel.SetActive(false);
        if (AdultPlayPanel) AdultPlayPanel.SetActive(false);
    }

    // ===== Top button actions (open panels) =====

    public void OpenFeedPanel()
    {
        HideAllDetailPanels();

        if (petStats.Stage == PetStage.Teen && TeenFoodPanel) TeenFoodPanel.SetActive(true);
        else if (petStats.Stage == PetStage.Adult && AdultFoodPanel) AdultFoodPanel.SetActive(true);
        else
        {
            // Baby stage: feed is instant (no detail panel)
            Debug.Log("Baby Feed uses FeedController directly.");
        }
    }

    public void OpenCleanPanel()
    {
        HideAllDetailPanels();

        if (petStats.Stage == PetStage.Teen && TeenCleanPanel) TeenCleanPanel.SetActive(true);
        else if (petStats.Stage == PetStage.Adult && AdultCleanPanel) AdultCleanPanel.SetActive(true);
        else
        {
            Debug.Log("Baby Clean uses FeedController directly.");
        }
    }

    public void OpenPlayPanel()
    {
        HideAllDetailPanels();

        if (petStats.Stage == PetStage.Teen && TeenPlayPanel) TeenPlayPanel.SetActive(true);
        else if (petStats.Stage == PetStage.Adult && AdultPlayPanel) AdultPlayPanel.SetActive(true);
        else
        {
            Debug.Log("Baby Play uses FeedController directly.");
        }
    }

    void CheckFinal()
    {
    if (petStats.CheckFinalComplete())
    {
        HideAllPanels();
        FinalPanel.SetActive(true);
    }
    }

}*/

using UnityEngine;

public class EvolutionUIManager : MonoBehaviour
{
    [Header("References")]
    public PetStats petStats;

    [Header("Models")]
    public GameObject BabyModel;
    public GameObject TeenModel;
    public GameObject AdultModel;

    [Header("Stage Panels")]
    public GameObject BabyPanel;
    public GameObject TeenPanel;
    public GameObject AdultPanel;

    [Header("Teen Detail Panels")]
    public GameObject TeenFoodPanel;
    public GameObject TeenCleanPanel;
    public GameObject TeenPlayPanel;

    [Header("Adult Detail Panels")]
    public GameObject AdultFoodPanel;
    public GameObject AdultCleanPanel;
    public GameObject AdultPlayPanel;

    [Header("Final Panel")]
    public GameObject FinalPanel;

    void Start()
    {
        UpdateStageUI();
        HideAllDetailPanels();

        if (FinalPanel)
            FinalPanel.SetActive(false);
    }

    // =========================
    // EVOLUTION CHECK
    // =========================
    public void CheckEvolution()
    {
        // Baby → Teen
        if (petStats.Stage == PetStage.Baby &&
            petStats.Energy >= 100 &&
            petStats.Happiness >= 100 &&
            petStats.Cleanliness >= 100)
        {
            petStats.Stage = PetStage.Teen;
            UpdateStageUI();
            return;
        }

        // Teen → Adult
        if (petStats.Stage == PetStage.Teen &&
            petStats.Energy >= 200 &&
            petStats.Happiness >= 200 &&
            petStats.Cleanliness >= 200)
        {
            petStats.Stage = PetStage.Adult;
            UpdateStageUI();
            return;
        }
    }

    // =========================
    // FINAL COMPLETION CHECK
    // =========================
    public void CheckFinal()
    {
        if (petStats.CheckFinalComplete())
        {
            HideAllPanels();

            if (FinalPanel)
                FinalPanel.SetActive(true);
        }
    }

    // =========================
    // STAGE UI + MODEL SWITCH
    // =========================
    public void UpdateStageUI()
    {
        // Models OFF
        if (BabyModel) BabyModel.SetActive(false);
        if (TeenModel) TeenModel.SetActive(false);
        if (AdultModel) AdultModel.SetActive(false);

        // Panels OFF
        HideAllPanels();

        // Enable correct stage
        if (petStats.Stage == PetStage.Baby)
        {
            if (BabyModel) BabyModel.SetActive(true);
            if (BabyPanel) BabyPanel.SetActive(true);
        }
        else if (petStats.Stage == PetStage.Teen)
        {
            if (TeenModel) TeenModel.SetActive(true);
            if (TeenPanel) TeenPanel.SetActive(true);
        }
        else if (petStats.Stage == PetStage.Adult)
        {
            if (AdultModel) AdultModel.SetActive(true);
            if (AdultPanel) AdultPanel.SetActive(true);
        }
    }

    // =========================
    // PANEL HELPERS
    // =========================
    public void HideAllPanels()
    {
        if (BabyPanel) BabyPanel.SetActive(false);
        if (TeenPanel) TeenPanel.SetActive(false);
        if (AdultPanel) AdultPanel.SetActive(false);

        HideAllDetailPanels();
    }

    public void HideAllDetailPanels()
    {
        if (TeenFoodPanel) TeenFoodPanel.SetActive(false);
        if (TeenCleanPanel) TeenCleanPanel.SetActive(false);
        if (TeenPlayPanel) TeenPlayPanel.SetActive(false);

        if (AdultFoodPanel) AdultFoodPanel.SetActive(false);
        if (AdultCleanPanel) AdultCleanPanel.SetActive(false);
        if (AdultPlayPanel) AdultPlayPanel.SetActive(false);
    }

    // =========================
    // TOP BUTTON ACTIONS
    // =========================
    public void OpenFeedPanel()
    {
        HideAllDetailPanels();

        if (petStats.Stage == PetStage.Teen && TeenFoodPanel)
            TeenFoodPanel.SetActive(true);
        else if (petStats.Stage == PetStage.Adult && AdultFoodPanel)
            AdultFoodPanel.SetActive(true);
    }

    public void OpenCleanPanel()
    {
        HideAllDetailPanels();

        if (petStats.Stage == PetStage.Teen && TeenCleanPanel)
            TeenCleanPanel.SetActive(true);
        else if (petStats.Stage == PetStage.Adult && AdultCleanPanel)
            AdultCleanPanel.SetActive(true);
    }

    public void OpenPlayPanel()
    {
        HideAllDetailPanels();

        if (petStats.Stage == PetStage.Teen && TeenPlayPanel)
            TeenPlayPanel.SetActive(true);
        else if (petStats.Stage == PetStage.Adult && AdultPlayPanel)
            AdultPlayPanel.SetActive(true);
    }

    public void ShowFinalPanel()
{
    // Hide all stage & detail panels
    if (BabyPanel) BabyPanel.SetActive(false);
    if (TeenPanel) TeenPanel.SetActive(false);
    if (AdultPanel) AdultPanel.SetActive(false);

    HideAllDetailPanels();

    // Hide models
    if (BabyModel) BabyModel.SetActive(false);
    if (TeenModel) TeenModel.SetActive(false);
    if (AdultModel) AdultModel.SetActive(false);

    // Show final screen
    if (FinalPanel)
        FinalPanel.SetActive(true);
}

}


