using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] private SphereCollider groundCollider;
    [SerializeField] private LayerMask groundMask;

    public bool isGrounded()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, transform.lossyScale.x / 2f, groundMask);

        if (colliders.Length > 0) return true;
        return false;
    }
}
