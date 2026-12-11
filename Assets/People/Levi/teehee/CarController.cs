using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Read only")]
    public bool active;
    public Vector3 velocity;
    public int playerIndex;

    [Space]

    [Header("Car Settings")]
    public float acceleration;
    public float maxSpeed;
    public float handling;
    public float drag;

    [Space]

    [Header("Ground Settings")]
    public float rayLength;
    public LayerMask ground;

    [Space]

    [Header("Refrences")]
    public Transform front, back;
    public TMP_Text lap1Text, lap2Text, lap3Text;
    [Space]
    public bool activateOnStart;

    Rigidbody rb;

    float speed;
    float tourque;

    bool backGrip;
    bool frontGrip;

    void Start()
    {
        //yep yep yep thats coderot right here
        rb = GetComponent<Rigidbody>();

        if (activateOnStart)
            ActivateCar();
    }

    [ContextMenu("Activate")]
    public void ActivateCar()
    {
        active = true;
        rb.isKinematic = false;

        transform.GetChild(0).GetChild(1).GetComponent<Rigidbody>().isKinematic = false;
        transform.GetChild(0).GetChild(2).GetComponent<Rigidbody>().isKinematic = false;
        transform.GetChild(0).GetChild(3).GetComponent<Rigidbody>().isKinematic = false;
        transform.GetChild(0).GetChild(4).GetComponent<Rigidbody>().isKinematic = false;
    }

    public void GetInput(InputAction.CallbackContext context)
    {
        //input
        speed = context.action.ReadValue<Vector2>().y;
        tourque = context.action.ReadValue<Vector2>().x;
    }

    void Update()
    {
        if (!active) return;

        //for reading ONLY
        velocity = rb.linearVelocity;

        //ground checks
        backGrip = Physics.Raycast(back.position, -transform.up, rayLength, ground);
        frontGrip = Physics.Raycast(front.position, -transform.up, rayLength, ground);
    }

    void FixedUpdate()
    {
        //no drag if not on groung
        if (backGrip)
            rb.linearDamping = drag;
        else
            rb.linearDamping = 0;

        //movement
        if (rb.linearVelocity.x < maxSpeed && rb.linearVelocity.x > -maxSpeed && rb.linearVelocity.z < maxSpeed && rb.linearVelocity.z > -maxSpeed && backGrip)
            rb.AddForce(transform.forward * (speed * acceleration), ForceMode.Acceleration);

        //turning
        if (rb.angularVelocity.y < maxSpeed && rb.angularVelocity.y > -maxSpeed && frontGrip)
            rb.AddTorque(transform.up * (tourque * handling), ForceMode.Acceleration);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(front.position, front.position - new Vector3(0, rayLength, 0));

        Gizmos.color = Color.red;
        Gizmos.DrawLine(back.position, back.position - new Vector3(0, rayLength, 0));
    }
}
