using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private Vector3 direction;

    private bool canObjectMove;

    private void FixedUpdate()
    {
        if (canObjectMove && TryGetComponent(out Rigidbody rb))
        {
            rb.Move(transform.position + speed * Time.fixedDeltaTime * direction, Quaternion.identity);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        canObjectMove = collision.gameObject.TryGetComponent<UVScroll>(out _);
    }

    private void OnCollisionExit(Collision collision)
    {
        canObjectMove = collision.gameObject.TryGetComponent<UVScroll>(out _);
    }
}
