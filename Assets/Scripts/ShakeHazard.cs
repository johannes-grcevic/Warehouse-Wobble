using MilkShake;
using System.Collections;
using UnityEngine;

public class ShakeHazard : MonoBehaviour
{
    [SerializeField] private ShakePreset shakePreset;
    [SerializeField] private Vector2 shakeFrequencyRange = new();
    [SerializeField] private float shakeForce = 10f;
    [SerializeField] private ForceMode shakeForceMode;

    private Shaker cameraShaker;
    private bool isShakeRunning = false;

    private void Awake()
    {
        cameraShaker = Camera.main.GetComponentInParent<Shaker>();
    }

    private void Update()
    {
        if (!isShakeRunning) StartCoroutine(ShakeCamera(shakePreset));
    }

    public IEnumerator ShakeCamera(ShakePreset preset)
    {
        isShakeRunning = true;  
        yield return new WaitForSeconds(Random.Range(shakeFrequencyRange.x, shakeFrequencyRange.y));
        
        ShakeInstance shake = cameraShaker.Shake(preset);
        AddShakeForce(shake);

        yield return new WaitUntil(() => shake.IsFinished);
        isShakeRunning = false;
    }

    private void AddShakeForce(ShakeInstance shake)
    {
        var storageItems = GameManager.Instance.StorageContainer.GetCurrentItems();

        foreach(GameObject item in storageItems)
        {
            if (item.TryGetComponent(out Rigidbody rb))
            {
                rb.AddForce(shake.ShakeParameters.PositionInfluence * shakeForce, shakeForceMode);
            }
        }
    }
}