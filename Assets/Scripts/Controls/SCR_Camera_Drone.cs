using UnityEngine;

public class SCR_Camera_Drone : MonoBehaviour, IInteractable, IControllable, IPickUp
{
    [Header("IInteractable")]
    [field: SerializeField] public string Name { get; set; }

    [Header("Properties")]
    [SerializeField] private Rigidbody droneRb;

    private Vector3 droneVol;
    private Vector3 transformPoint;
    private float throwTimer = 0f;
    private bool isThrown;
    private bool travelToPoint;

    private void Update()
    {
        if (isThrown == true)
        {
           float speed = Vector3.Magnitude(droneRb.linearVelocity);

            Debug.Log($"Drone Speed: {speed}");
            Debug.Log($"Throw Timer: {throwTimer}");

            if (speed <= 0.4f)
            {
                throwTimer += Time.deltaTime;
                if (throwTimer <= 2) return;


                droneRb.isKinematic = true;
                transformPoint = transform.position + new Vector3(0f, 1f, 0f);

                throwTimer = 0f;
                isThrown = false;
                travelToPoint = true;
            }
            else throwTimer = 0;
        }

        if (travelToPoint == true)
        {
            transform.position = Vector3.SmoothDamp(transform.position, transformPoint, ref droneVol, 2f);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, 0f, 0f), 1f);
        }
 
    }

    public void PrimaryClick(bool _isHeld)
    {
        Debug.Log("Camera has no activity in [PrimaryClick()] Function");
    }

    public void SecondaryClick()
    {
        Debug.Log("Camera has no response to [SecondaryClick()] Function");
    }

    public void Move(Vector2 _input)
    {
        Debug.Log("TripodController has no activity in [Move()] Function");
    }

    public void Sprint(bool isSprinting)
    {
        Debug.Log("Camera has no activity in [Sprint()] Function");
    }

    public void Jump()
    {
        Debug.Log("Camera has no activity in [Jump()] Function");
    }

    public void Look(Vector2 _input)
    {
        Debug.Log("Camera has no activity in [Look()] Function");
    }

    public void Rotate(bool isHeld)
    {
        Debug.Log("Camera has no activity in [Rotate()] Function");
    }

    public void Interact(bool _isHeld)
    {
        PickUp();
    }

    public void PickUp()
    {
        isThrown = false;
        travelToPoint = false;

        PlayerManager.Instance.PickedUpItem(this);
    }

    public void Throw()
    {
        isThrown = true;
        Debug.Log("Drone has been thrown");
    }
}
