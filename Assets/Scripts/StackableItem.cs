using UnityEngine;
using DestroyIt;
using MilkShake;

[RequireComponent(typeof(Rigidbody))]
public class StackableItem : MonoBehaviour
{
    [SerializeField] private ShakePreset breakShakePreset;
    
    private Rigidbody itemRB;
    private Shaker cameraShaker;
    
    private void Awake()
    {
        itemRB = GetComponent<Rigidbody>();
        cameraShaker = Camera.main.GetComponentInParent<Shaker>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("StorageItem")) return;
        
        Vector3 normal = collision.GetContact(0).normal;

        // Check if the collision is on top of the item
        if (Vector3.Dot(normal, Vector3.down) > 0.7f)
        {
            //Debug.Log(collision.gameObject.name + " is on top of " + gameObject.name + " with a mass of " + collision.rigidbody.mass);

            if (collision.rigidbody.mass > itemRB.mass && TryGetComponent(out Destructible dest))
            {
                // destroy the item
                dest.ApplyDamage(dest.TotalHitPoints);

                // apply camera shake effect
                cameraShaker.Shake(breakShakePreset);
            }
        }
    }

    private void OnDestroy()
    {
        GameManager.Instance.StorageContainer.RemoveItem(gameObject);
    }
}
