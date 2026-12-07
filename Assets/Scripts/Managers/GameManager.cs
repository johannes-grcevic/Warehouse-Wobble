using ButtonPack;

public class GameManager : Singleton<GameManager>
{
    private CountdownTimer countdownTimer;
    private StorageContainer storageContainer;
    private PressController buttonPressController;

    protected override void Awake()
    {
        base.Awake();

        countdownTimer = FindFirstObjectByType<CountdownTimer>();
        storageContainer = FindFirstObjectByType<StorageContainer>();
        buttonPressController = FindFirstObjectByType<PressController>();

        buttonPressController.OnPress1.AddListener(OnShipmentButtonPressed);
    }

    private void OnShipmentButtonPressed()
    {
        if (!storageContainer.IsFull()) return;

        countdownTimer.StartCountdown();
        countdownTimer.GetTimer().OnStopped += OnStabilityCountdownEnd;
    }

    private void OnStabilityCountdownEnd()
    {
        if (!storageContainer.IsFull()) return;

        storageContainer.Empty();
    }
}
