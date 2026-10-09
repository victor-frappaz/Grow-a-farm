using System;
using UnityEngine;

public class PlayerMoney : MonoBehaviour
{
    public static PlayerMoney Instance { get; private set; }

    public EventHandler<OnMoneyAmountChangedEventArgs> OnMoneyAmountChanged;
    public class OnMoneyAmountChangedEventArgs : EventArgs
    {
        public float moneyAmount;
    }
    private float moneyAmount = 0f;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        PlayerInteract.Instance.OnSelectedGameObjectChanged += PlayerInteract_OnSelectedGameObjectChanged;
    }

    private void PlayerInteract_OnSelectedGameObjectChanged(object sender, EventArgs e)
    {
        moneyAmount++;
        OnMoneyAmountChanged?.Invoke(this, new OnMoneyAmountChangedEventArgs
        {
            moneyAmount = moneyAmount
        });
    }

}
