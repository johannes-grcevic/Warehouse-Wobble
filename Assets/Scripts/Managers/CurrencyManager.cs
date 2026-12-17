using TMPro;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CurrencyManager : Singleton<CurrencyManager>
{
    [SerializeField] private TMP_Text currencyText;
    [SerializeField] private AudioClip addCashSound;

    private AudioSource audioSource;
    
    private int cashAmount = 0;

    protected override void Awake()
    {
        base.Awake();

        audioSource = GetComponent<AudioSource>();
    }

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

        audioSource.PlayOneShot(addCashSound);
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
