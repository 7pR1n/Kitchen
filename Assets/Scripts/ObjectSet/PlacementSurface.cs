using UnityEngine;
using UnityEngine.UI;

public class PlacementSlot : MonoBehaviour
{
    public bool IsOccupied { get; private set; }
    public ObjectGrabbable Occupant { get; private set; }

    private const string TagPan = "Pan";
    private ObjectGrabbable Frying;
    [SerializeField] public Transform Anchor;

    public bool TryOccupy(ObjectGrabbable obj, string tag)
    {
        if (IsOccupied || tag != TagPan) { return false; }

        //Debug.Log(tag);

        IsOccupied = true;

        Occupant = obj;

        if (Occupant.puttingObject != null ) 
        { 
            Frying = Occupant.puttingObject; 

        } 

        return true;
    }

    public void StartFrying()
    {
        if (Frying != null)
        {

            Frying.fs.StartFrying();

        }
    }

    public void EndFrying()
    {
        if (Frying != null)
        {

            Frying.fs.EndFrying();

        }
    }

    public void ClearIfMatches()
    {
        if (Frying != null) { Frying.fs.EndFrying(); }
        Occupant = null; IsOccupied = false;
    }
}
