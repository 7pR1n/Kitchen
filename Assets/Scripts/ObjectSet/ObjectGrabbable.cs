using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class ObjectGrabbable : MonoBehaviour
{
    private const int DefaultLayer = 0;
    private const int DraggableLayer = 8;
    private const int OnPanLayer = 11;
    private const int IgnoreAll = 10;

    [SerializeField] private Vector3 holdRotationOffsetEuler = new Vector3(0f, -90f, 0f);
    [SerializeField] private Transform KeepObjectTransform;
    [SerializeField] private GameObject ProgressBar;

    private Rigidbody rb;
    private Transform objectGrabPointTransform;
    public ObjectGrabbable puttingObject { get; set; }

    private PlacementSlot slot;
    private bool prevIsKinematic;

    public void Grab(Transform objectGrabPointTransform, bool isPut = false, bool InAnchor = false, PlacementSlot slot = null)
    {
        
        this.objectGrabPointTransform = objectGrabPointTransform; // Объявление точки где будет лежать объект
        // Старые значения
        //prevUseGravity = rb.useGravity;
        //prevConstraints = rb.constraints;
        prevIsKinematic = rb.isKinematic;

        rb.useGravity = false;

        if (isPut)
        {
            rb.isKinematic = true;
            rb.transform.localPosition = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;

            this.gameObject.layer = OnPanLayer;

        } else if (InAnchor) 
        {
            this.slot = slot;

            rb.MoveRotation(objectGrabPointTransform.rotation * Quaternion.Euler(holdRotationOffsetEuler));
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            
            this.gameObject.layer = DefaultLayer;
        }
        else
        {
            if (this.slot != null) { this.slot.ClearIfMatches(); }

            rb.constraints = RigidbodyConstraints.FreezeRotation;
            this.gameObject.layer = DraggableLayer;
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

        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None;
        rb.isKinematic = prevIsKinematic;
    }

    public void StartProgress() 
    {
        ProgressBar.SetActive(true);
    }
    public void EndProgress()
    {
        ProgressBar.SetActive(false);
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
