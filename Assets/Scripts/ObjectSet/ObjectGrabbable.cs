using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObjectGrabbable : MonoBehaviour
{
    private const int DraggableLayer = 8;
    private const int DefaultLayer = 0;

    [SerializeField] private Vector3 holdRotationOffsetEuler = new Vector3(0f, -90f, 0f);
    [SerializeField] private Transform KeepObjectTransform;

    private Rigidbody rb;
    private Transform objectGrabPointTransform;
    private ObjectGrabbable puttingObject;

    private bool prevUseGravity;
    private RigidbodyConstraints prevConstraints;
    private bool prevIsKinematic;

    public void Grab(Transform objectGrabPointTransform, bool isPut = false)
    {
        this.gameObject.layer = DraggableLayer;
        this.objectGrabPointTransform = objectGrabPointTransform; // Объявление точки где будет лежать объект

        // Старые значения
        prevUseGravity = rb.useGravity;
        prevConstraints = rb.constraints;
        prevIsKinematic = rb.isKinematic;

        rb.useGravity = false;

        if (isPut)
        {
            rb.isKinematic = true;
            rb.MoveRotation(objectGrabPointTransform.rotation * Quaternion.Euler(holdRotationOffsetEuler));
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    public void Put(ObjectGrabbable objectGrabbable)
    {
        
        if (KeepObjectTransform != null)
        {
            puttingObject = objectGrabbable;

            puttingObject.Grab(KeepObjectTransform, true);

            puttingObject.transform.SetParent(KeepObjectTransform, false);

        }
    }

    public void Drop()
    {
        this.gameObject.layer = DefaultLayer;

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

            rb.MovePosition(objectGrabPointTransform.position);
            rb.MoveRotation(targetRotation);

        }

    }
}
