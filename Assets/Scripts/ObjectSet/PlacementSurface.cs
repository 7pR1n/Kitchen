using UnityEngine;

public class PlacementSlot : MonoBehaviour
{
    public bool IsOccupied { get; private set; }
    public ObjectGrabbable Occupant { get; private set; }
    [SerializeField] public Transform Anchor;
    public bool TryOccupy(ObjectGrabbable obj)
    {
        if (IsOccupied) return false;

        IsOccupied = true;
        Occupant = obj;

        return true;
    }
    public void ClearIfMatches(ObjectGrabbable obj)
    {
        if (Occupant == obj) { Occupant = null; IsOccupied = false; }
    }
}
