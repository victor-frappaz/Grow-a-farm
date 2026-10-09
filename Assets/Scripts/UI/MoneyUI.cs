using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    private TextMeshProUGUI moneyAmountText;

    private void Awake()
    {
        moneyAmountText = GetComponent<TextMeshProUGUI>();
    }
    void Start()
    {
        PlayerMoney.Instance.OnMoneyAmountChanged += PlayerMoney_OnMoneyAmountChanged;

        moneyAmountText.text = "0";
    }

    private void PlayerMoney_OnMoneyAmountChanged(object sender, PlayerMoney.OnMoneyAmountChangedEventArgs e)
    {
        moneyAmountText.text = e.moneyAmount.ToString();
    }
}
