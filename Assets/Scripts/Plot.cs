using System;
using UnityEngine;

public class Plot : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject selected;

    [SerializeField] private GameObject[] growStageVisualsArray;
    [SerializeField] private GameObject[] selectedGrowStageVisualsArray;
    private GameObject currentGrowthStageVisual;
    private GameObject currentSelectedGrowthStageVisual;

    private enum GrowthStage { 
        Dry,
        Wet,
        Crop,
        MiddleSizedCrop,
        AlmostHarvestable,
        Harvestable
    }

    private GrowthStage growthStage;

    private void Awake()
    {
        growthStage = GrowthStage.Dry;
    }

    private void Start()
    {
        HideSelected();

        currentGrowthStageVisual = growStageVisualsArray[(int)GrowthStage.Dry];
        currentSelectedGrowthStageVisual = selectedGrowStageVisualsArray[(int)GrowthStage.Dry];

        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedObjectChanged;
    }

    public void ShowSelected()
    {
        selected.SetActive(true);
    }

    public void HideSelected()
    {
        selected.SetActive(false);
    }
    public void Interact()
    {
        if(growthStage == GrowthStage.Harvestable)
        {
            growthStage = GrowthStage.Dry;
            return;
        }
        if (growthStage == GrowthStage.Crop || growthStage == GrowthStage.MiddleSizedCrop || growthStage == GrowthStage.AlmostHarvestable)
        {
            return;
        }
        growthStage++;
        UpdateGrowthStageVisual();
    }

    public void UpdateGrowthStageVisual()
    {
        currentGrowthStageVisual.SetActive(false);
        currentGrowthStageVisual = growStageVisualsArray[(int)growthStage];
        currentGrowthStageVisual.SetActive(true);


        currentSelectedGrowthStageVisual.SetActive(false);
        currentSelectedGrowthStageVisual = selectedGrowStageVisualsArray[(int)growthStage];
        currentSelectedGrowthStageVisual.SetActive(true);
    }

    private void PlayerInteract_OnSelectedObjectChanged(object sender, PlayerInteract.OnSelectedGameObjectChangedEventArgs e)
    {
        if (e.selectedGameObject == gameObject)
        {
            ShowSelected();
        }
        else
        {
            HideSelected();
        }
    }
}
