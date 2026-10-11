using System;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class PlayerRessources : MonoBehaviour
{
    public static PlayerRessources Instance { get; private set; }

    public EventHandler<OnMoneyAmountChangedEventArgs> OnMoneyAmountChanged;
    public class OnMoneyAmountChangedEventArgs : EventArgs
    {
        public int moneyAmount;
    }

    public EventHandler<OnLogAmountChangedEventArgs> OnLogAmountChanged;
    public class OnLogAmountChangedEventArgs : EventArgs
    {
        public int logAmount;
    }

    private int logAmount = 0;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        PlayerInteract.Instance.OnInteract += PlayerInteract_OnInteract;
        //Tree.OnAnyTreeCut += Tree_OnAnyTreeCut;
    }

    private void PlayerInteract_OnInteract(object sender, EventArgs e)
    {
        /*moneyAmount+=97;
        OnMoneyAmountChanged?.Invoke(this, new OnMoneyAmountChangedEventArgs
        {
            moneyAmount = moneyAmount
        });*/
    }

    public void AddLogsAmount(int _logAmount)
    {
        this.logAmount += _logAmount;
        OnLogAmountChanged?.Invoke(this, new OnLogAmountChangedEventArgs
        {
            logAmount = logAmount
        });
    }

    /*private void Tree_OnAnyTreeCut(object sender, EventArgs e)
    {
        Debug.Log("Log amount updated in controller");
        logAmount += 3;
        OnLogAmountChanged?.Invoke(this, new OnLogAmountChangedEventArgs
        {
            logAmount = logAmount
        });
        
    }*/


}
