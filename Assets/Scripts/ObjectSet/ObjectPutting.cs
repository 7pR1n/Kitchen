using UnityEngine;

public class ObjectPutting : MonoBehaviour
{
    private Transform objectGrabPointTransform;
    private Rigidbody rb;
    //private Collider cl;
    [SerializeField] private Vector3 holdRotationOffsetEuler = new Vector3(0f, 45f, 0f);
    private bool prevUseGravity;
    private RigidbodyConstraints prevConstraints;
    private bool prevIsKinematic;
    
    public void Put(Transform objectGrabPoint)
    {
        objectGrabPointTransform = objectGrabPoint;

        rb.position = objectGrabPointTransform.position;
        rb.rotation = objectGrabPointTransform.rotation * Quaternion.Euler(holdRotationOffsetEuler);
        // "замираем"
        rb.linearVelocity = Vector3.zero;   // для новых версий Unity
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;

    }

    public void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
}
