using EzySlice;
using UnityEngine;

public class SliceObject : MonoBehaviour
{
    [SerializeField] private Transform startSlicePoint;
    [SerializeField]  private Transform endSlicePoint;
    [SerializeField]  private LayerMask sliceableLayer; // Определяет объект для разрезания
    [SerializeField]  private VelocityEstimator velocityEstimator;
    [SerializeField] private float minBoundsMagnitude;

    public Material crossSectionMaterial;

    private float cutForce = 20f;
    

    // FixedUpdate
    void Update()
    {
        bool hasHit = Physics.Linecast(startSlicePoint.position, endSlicePoint.position, out RaycastHit hit, sliceableLayer);

        if (hasHit)
        {
            GameObject target = hit.transform.gameObject;
            Slice(target);
        }
    }

    

    public void Slice(GameObject target)
    {
        Vector3 velocity = velocityEstimator.GetVelocityEstimate();
        Vector3 planeNormal = Vector3.Cross(endSlicePoint.position - startSlicePoint.position, velocity);
        planeNormal.Normalize();

        SlicedHull hull = target.Slice(endSlicePoint.position, planeNormal);

        if (hull != null)
        {
            GameObject upperHull = hull.CreateUpperHull(target, crossSectionMaterial);
            //SetupSlicedComponent(upperHull);

            GameObject lowerHull = hull.CreateLowerHull(target, crossSectionMaterial);
            //SetupSlicedComponent(lowerHull);
            GameObject[] parts = {upperHull, lowerHull};

            TooSmall(parts);  
            Destroy(target); 
        }
    }

    private void TooSmall(GameObject[] parts)
    {

        foreach (GameObject part in parts)
        {
            var r = part.GetComponentInChildren<Renderer>();

            if (r == null) return;

            Vector3 size = r.bounds.size;
            float magnitude = size.magnitude; 

            if (magnitude < minBoundsMagnitude)
            {
                Destroy(part);
            } else
            {
                SetupSlicedComponent(part);
            }
        }
    }

    public void SetupSlicedComponent(GameObject slicedObject)
    {
        Rigidbody rb = slicedObject.AddComponent<Rigidbody>();
        MeshCollider collider = slicedObject.AddComponent<MeshCollider>();

        slicedObject.layer = LayerMask.NameToLayer("Sliceable");
        slicedObject.tag = slicedObject.name;

        collider.convex = true;
        rb.AddExplosionForce(cutForce, slicedObject.transform.position, 1);
    }
}
