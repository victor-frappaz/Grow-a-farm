using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static PlayerRessources;

public class LogAmountUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI logAmountText;


    void Start()
    {
        PlayerRessources.Instance.OnLogAmountChanged += PlayerRessources_OnLogAmountChanged;

        logAmountText.text = "0";
    }

    private void PlayerRessources_OnLogAmountChanged(object sender, OnLogAmountChangedEventArgs e)
    {
        logAmountText.text = e.logAmount.ToString();
    }



}
