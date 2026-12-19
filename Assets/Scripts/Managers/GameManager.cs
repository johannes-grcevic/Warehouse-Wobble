using ButtonPack;

public class GameManager : Singleton<GameManager>
{
    public StorageContainer StorageContainer { get; private set; }

    private CountdownTimer countdownTimer;
    private PressController buttonPressController;
    private HandleClick buttonHandleClick;

    protected override void Awake()
    {
        base.Awake();

        countdownTimer = FindAnyObjectByType<CountdownTimer>();
        StorageContainer = FindAnyObjectByType<StorageContainer>();
        buttonPressController = FindAnyObjectByType<PressController>();
        buttonHandleClick = FindAnyObjectByType<HandleClick>();


        buttonPressController.OnPress1.AddListener(OnShipmentButtonPressed);

        StorageContainer.OnItemAdded += OnStorageContainerItemAdded;
        StorageContainer.OnItemRemoved += OnStorageContainerItemRemoved;
    }

    private void OnDestroy()
    {
        StorageContainer.OnItemAdded -= OnStorageContainerItemAdded;
        StorageContainer.OnItemRemoved -= OnStorageContainerItemRemoved;
    }

    private void OnStorageContainerItemAdded()
    {
        if (StorageContainer.IsFull())
        {
            buttonHandleClick.SetButtonColor("#32CD32");
        }
    }

    private void OnStorageContainerItemRemoved()
    {
        if (!StorageContainer.IsFull())
        {
            buttonHandleClick.SetButtonColor("#FF0000");
        }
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
