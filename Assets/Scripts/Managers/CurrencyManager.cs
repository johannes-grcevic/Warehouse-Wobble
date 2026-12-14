using TMPro;
using UnityEngine;

public class CurrencyManager : Singleton<CurrencyManager>
{
    [SerializeField] private TMP_Text currencyText;
    
    private int cashAmount = 0;

    private void Start()
    {
        OnCurrencyTextUpdated(cashAmount);
    }

    public void AddCash(int value)
    {
        if (cashAmount + value < 0)
        {
            cashAmount = 0;
        }
        else
        {
            cashAmount += value;
        }

        OnCurrencyTextUpdated(cashAmount);
    }

    public void RemoveCash(int value)
    {
        if (cashAmount - value < 0)
        {
            cashAmount = 0;
        }
        else
        {
            cashAmount -= value;
        }

        OnCurrencyTextUpdated(cashAmount);
    }

    public int GetCashAmount()
    {
        return cashAmount;
    }

    public void OnCurrencyTextUpdated(int value)
    {
        currencyText.SetText("Cash: ${0}", value);
    }
}
