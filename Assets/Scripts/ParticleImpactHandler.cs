using UnityEngine;

public class ParticleImpactHandler : MonoBehaviour
{
    [SerializeField] private string itemTag;
    [SerializeField] private Vector3 impactForce = new();
    [SerializeField] private ForceMode mode;
    
    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag(itemTag) && other.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(impactForce, mode);
        }
    }
}
