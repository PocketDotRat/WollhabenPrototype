using UnityEngine;

public class PlaceableController : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private Transform camTransform;
    [SerializeField] private IPlaceable selectedPlaceable;
    [SerializeField] private LayerMask placeableMask;

    public void StartPlacingObject(IPlaceable _object)
    {
        selectedPlaceable = _object;
    } 

    public bool isPlacing()
    {
        if (selectedPlaceable != null) return true;
        else return false;
    }

    public void MovePlaceableObject()
    {
        RaycastHit hit;
        if (Physics.Raycast(camTransform.position, camTransform.forward, out hit, 2f, placeableMask))
        {
            selectedPlaceable.MoveObject(hit.point);
        }
    }

    public void ExitPlacing()
    {
        selectedPlaceable.ExitPlacing();
        selectedPlaceable = null;
    }
}
