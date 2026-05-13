using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class ObjectGrabbable : MonoBehaviour
{
    private const int DefaultLayer = 0;
    private const int DraggableLayer = 8;
    private const int OnPanLayer = 11;

    [SerializeField] private Vector3 holdRotationOffsetEuler = new Vector3(0f, -90f, 0f);
    [SerializeField] private Transform KeepObjectTransform;
    
    //[SerializeField] private Slider slider;
    [SerializeField] private GameObject cookedMeat;
    [SerializeField] private Transform objectGrabPointTransform;

    public FryingScript fs { get; private set; }
    private Rigidbody rb;
    public ObjectGrabbable puttingObject { get; set; }

    private PlacementSlot slot;
    //private bool prevIsKinematic;
    private string prevTag;

    public void Grab(Transform objectGrabPointTransform, string newTag = null, bool isPut = false, bool InAnchor = false, PlacementSlot slot = null)
    {
        
        this.objectGrabPointTransform = objectGrabPointTransform; // Объявление точки где будет лежать объект

        if (newTag != null)
        {
            prevTag = this.tag;
            this.tag = newTag;
        }
        
        //prevIsKinematic = rb.isKinematic;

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
            if (this.slot != null) {this.tag = prevTag; this.slot.ClearIfMatches(); }

            rb.constraints = RigidbodyConstraints.FreezeRotation;
            this.gameObject.layer = DraggableLayer;

            
        }
    }

    public void Put(ObjectGrabbable objectGrabbable, string newTag = null)
    {
        
        if (KeepObjectTransform != null)
        {
            puttingObject = objectGrabbable;

            puttingObject.Grab(KeepObjectTransform, newTag, true);

            puttingObject.transform.SetParent(KeepObjectTransform, false);

        }
    }

    public void Drop()
    {
        this.gameObject.layer = DefaultLayer;

        objectGrabPointTransform = null;

        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None;
        rb.isKinematic = false;

        if (prevTag != null) { this.tag = prevTag; }
        
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        fs = GetComponent<FryingScript>();
    }

    private void FixedUpdate()
    {
        if (objectGrabPointTransform != null)
        {
            Quaternion targetRotation = objectGrabPointTransform.rotation * Quaternion.Euler(holdRotationOffsetEuler);

            rb.MovePosition(objectGrabPointTransform.position);
            rb.MoveRotation(targetRotation);

        }

        if (puttingObject != null && puttingObject.fs != null && puttingObject.fs.IsFry) 
        { 
            cookedMeat.SetActive(true);
            cookedMeat.transform.SetParent(null, true);
            puttingObject.gameObject.SetActive(false);
            //puttingObject.transform.SetParent(null, true);
            puttingObject = null; 
        
        }
    }
}
