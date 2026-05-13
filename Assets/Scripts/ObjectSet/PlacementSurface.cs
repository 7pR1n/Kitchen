using UnityEngine;
using UnityEngine.UI;

public class PlacementSlot : MonoBehaviour
{
    public bool IsOccupied { get; private set; }
    public ObjectGrabbable Occupant { get; private set; }
    private ObjectGrabbable Frying;
    [SerializeField] public Transform Anchor;
    public bool TryOccupy(ObjectGrabbable obj)
    {
        if (IsOccupied) { return false; }

        IsOccupied = true;

        Occupant = obj;
        if(Occupant.puttingObject != null)
        {
            Frying = Occupant.puttingObject;

            Frying.StartProgress();
        }
        return true;
    }
    public void ClearIfMatches()
    {
        if (Frying != null) { Frying.EndProgress(); }
        Occupant = null; IsOccupied = false;
    }
}
