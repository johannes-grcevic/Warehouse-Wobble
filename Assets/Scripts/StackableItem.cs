using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class StackableItem : MonoBehaviour
{
    [SerializeField] private AudioClip crushSound;
    
    private Rigidbody itemRB;
    
    private void Awake()
    {
        itemRB = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("StorageItem")) return;
        
        Vector3 normal = collision.GetContact(0).normal;

        if (Vector3.Dot(normal, Vector3.down) > 0.7f)
        {
            //Debug.Log(collision.gameObject.name + " is on top of " + gameObject.name + " with a mass of " + collision.rigidbody.mass);

            if (collision.rigidbody.mass > itemRB.mass)
            {
                StartCoroutine(AudioManager.Instance.PlayOneShotDelayed(crushSound, 0.9f));
                Destroy(gameObject, 1f);
            }
        }
    }

    private void OnDestroy()
    {
        GameManager.Instance.StorageContainer.RemoveItem(gameObject);
    }
}
