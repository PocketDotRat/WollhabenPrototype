using Unity.VisualScripting;
using UnityEngine;

public class ItemHolder : MonoBehaviour
{
    [SerializeField] private Collider playerCollider;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float heldItemSpeed = 0.5f;
    [SerializeField] private float heldMaxDistance = 0.2f;

    private IPickUp pickUpScript;
    private GameObject pickUpObj;
    private Rigidbody pickUpRb;
    private Collider pickUpCol;
    private Vector3 pickUpVol;
    private bool holdingItem;

    public void Update()
    {
        if (holdingItem == false) return;

        pickUpObj.transform.position = Vector3.SmoothDamp(pickUpObj.transform.position, transform.position, ref pickUpVol, heldItemSpeed);
        pickUpObj.transform.rotation = transform.rotation;


        if (Vector3.Distance(pickUpObj.transform.position, transform.position) > heldMaxDistance)
        {
            //Debug.Log("Distance Exceeded");

            Vector3 distance = pickUpObj.transform.position - transform.position;

            distance.Normalize();
            distance *= heldMaxDistance;

            pickUpObj.transform.position = transform.position + distance;
        }
    }

    public void StartHoldingItem(MonoBehaviour _itemToHold)
    {
        transform.rotation = new Quaternion(0f, 0f, 0f, 0f);

        pickUpObj = _itemToHold.gameObject;
        pickUpObj.layer = 7;
        foreach (Transform child in pickUpObj.transform) child.gameObject.layer = 7;
        pickUpScript = pickUpObj?.GetComponent<IPickUp>();
        pickUpRb = pickUpObj.GetComponent<Rigidbody>();
        pickUpCol = pickUpObj.GetComponent<Collider>();

        Physics.IgnoreCollision(pickUpCol, playerCollider, true);
        pickUpRb.isKinematic = true;

        holdingItem = true;
    }

    public void DropItem()
    {
        StopClipping();

        Physics.IgnoreCollision(pickUpCol, playerCollider, false);
        pickUpObj.layer = 6;
        foreach (Transform child in pickUpObj.transform) child.gameObject.layer = 6;
        pickUpRb.isKinematic = false;

        pickUpScript = null;
        pickUpObj = null;
        pickUpRb = null;
        pickUpCol = null;

        holdingItem = false;
    }

    public void ThrowItem(float _throwPower)
    {
        if (holdingItem == false) return;

        StopClipping();
        
        pickUpRb.isKinematic = false;
        pickUpRb.AddForce(cameraTransform.forward * _throwPower);
        if (pickUpScript != null) pickUpScript.Throw();
        
        DropItem();
    }

    public void RotateObject(float xRotation, float yRotation)
    {
        transform.Rotate(Vector3.down, xRotation, Space.World);
        transform.Rotate(Vector3.right, yRotation, Space.World);
    }

    public bool isHolding()
    {
        return holdingItem;
    }

    private void StopClipping() 
    {
        float clipRange = Vector3.Distance(pickUpRb.transform.position, transform.position); 
  
        RaycastHit[] hits;
        hits = Physics.RaycastAll(transform.position, transform.TransformDirection(Vector3.forward), clipRange);
  
        if (hits.Length > 1) pickUpObj.transform.position = transform.position + new Vector3(0f, -0.5f, 0f);
        
    }
}
