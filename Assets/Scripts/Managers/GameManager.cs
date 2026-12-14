using ButtonPack;
using UnityEngine.Events;

public class GameManager : Singleton<GameManager>
{
    public StorageContainer StorageContainer { get; private set; }

    private CountdownTimer countdownTimer;
    private PressController buttonPressController;

    protected override void Awake()
    {
        base.Awake();

        countdownTimer = FindAnyObjectByType<CountdownTimer>();
        StorageContainer = FindAnyObjectByType<StorageContainer>();
        buttonPressController = FindAnyObjectByType<PressController>();

        buttonPressController.OnPress1.AddListener(OnShipmentButtonPressed);
    }

    private void OnShipmentButtonPressed()
    {
        if (!StorageContainer.IsFull()) return;

        countdownTimer.StartCountdown();
        countdownTimer.GetTimer().OnStopped += OnShipmentSent;
    }

    private void OnShipmentSent()
    {
        if (!StorageContainer.IsFull()) return;

        StorageContainer.Empty();

        // add cash for each successful shipment
        CurrencyManager.Instance.AddCash(50);
    }
}
