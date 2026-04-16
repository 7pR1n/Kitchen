using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObjectGrabbable : MonoBehaviour
{
    [SerializeField] private float positionLerpSpeed = 12f;
    [SerializeField] private float rotationLerpSpeed = 14f;
    [SerializeField] private Vector3 holdRotationOffsetEuler = new Vector3(0f, 45f, 0f);

    private Rigidbody rb;
    private Transform objectGrabPointTransform;

    private bool prevUseGravity;
    private RigidbodyConstraints prevConstraints;
    private bool prevIsKinematic;

    public void Grab(Transform objectGrabPointTransform)
    {
        this.objectGrabPointTransform = objectGrabPointTransform; // Объявление точки где будет лежать объект

        // Старые значения
        prevUseGravity = rb.useGravity;
        prevConstraints = rb.constraints;
        prevIsKinematic = rb.isKinematic;

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

    }

    public void Drop()
    {
        objectGrabPointTransform = null;

        rb.useGravity = prevUseGravity;
        rb.constraints = prevConstraints;
        rb.isKinematic = prevIsKinematic;
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (objectGrabPointTransform != null)
        {
            Quaternion targetRotation = objectGrabPointTransform.rotation * Quaternion.Euler(holdRotationOffsetEuler);

            //Vector3 nextPos = Vector3.Lerp(rb.position, objectGrabPointTransform.position, Time.fixedDeltaTime * positionLerpSpeed);
            //Quaternion nextRot = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * rotationLerpSpeed);
            rb.MovePosition(objectGrabPointTransform.position);
            rb.MoveRotation(targetRotation);

        }

    }
}
