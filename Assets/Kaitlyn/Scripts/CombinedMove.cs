using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CombinedMove : MonoBehaviour
{
    public float accelerate = 15f;
    public bool canMove;

    public float topSpeed = 20;
    public Rigidbody rb;

    public bool IsGrounded;

    public bool clamping;
    [Tooltip("If true only move along Z-axis, if false, the X-axis.")]
    public bool clampedX; // clamping x makes you walk with w and s

    private float moveHorizontal;
    private float moveVertical;
    public bool moving;
    public FirstPersonCam camControl;
    public CinemachineCamera sideScrollerCam;
    public Animator animator;
    public Vector3 direction;
    private Vector3 lastDirection;

    private InputSystem_Actions _controls;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        canMove = true;
        camControl = FindAnyObjectByType<FirstPersonCam>();
        _controls = FindAnyObjectByType<TorsoMovement>()._controls;

        _controls.Player.Move.performed += ctx =>
        {
            if(!canMove) return;
            moveHorizontal = ctx.ReadValue<Vector2>().x;
            moveVertical = ctx.ReadValue<Vector2>().y;

            Movement(ctx);

            moving = true;
        };

        _controls.Player.Move.canceled += ctx =>
        {
            direction = Vector3.zero;
            moving = false;
        };

        canMove = false;
        this.gameObject.SetActive(false);
    }


    void OnEnable()
    {
        if(_controls != null)
            _controls.Enable();
    }

    void Update()
    {

        if (canMove)
        {
            if (direction.sqrMagnitude > 0.01f)
            {
                lastDirection = new Vector3(direction.x, 0f, direction.z);
            }

            #region Animator Stuff
            if (clampedX)
            {
                if (lastDirection.z > 0)
                {
                    animator.GetComponent<SpriteRenderer>().flipX = false;
                }
                else if (lastDirection.z < 0)
                {
                    animator.GetComponent<SpriteRenderer>().flipX = true;
                }
                else
                {
                    animator.GetComponent<SpriteRenderer>().flipX = false;
                }
            }
            else
            {
                if (lastDirection.x > 0)
                {
                    animator.GetComponent<SpriteRenderer>().flipX = false;
                }
                else if (lastDirection.x < 0)
                {
                    animator.GetComponent<SpriteRenderer>().flipX = true;
                }
                else
                {
                    animator.GetComponent<SpriteRenderer>().flipX = false;
                }
            }

            if (direction.sqrMagnitude > 0.01f)
            {
                animator.SetBool("Running", true);
            }
            else
            {
                animator.SetBool("Running", false);
            }
            #endregion

            if (clamping)
            {

                if (clampedX)
                {
                    direction.x = 0;

                    sideScrollerCam.transform.rotation = Quaternion.Euler(1.5f, -90, 0);

                    animator.transform.rotation = Quaternion.Euler(0, -90, 0);
                }
                else
                {
                    direction.z = 0;

                    sideScrollerCam.transform.rotation = Quaternion.Euler(1.5f, 0, 0);

                    animator.transform.rotation = Quaternion.Euler(0, 0, 0);
                }

                rb.AddForce(direction * accelerate);

                rb.linearVelocity = new Vector3
                (
                   Mathf.Clamp(rb.linearVelocity.x, -topSpeed, topSpeed),
                    Mathf.Clamp(rb.linearVelocity.y, -topSpeed, topSpeed),
                   Mathf.Clamp(rb.linearVelocity.z, -topSpeed, topSpeed)
                );
            }
            else
            {
                rb.AddForce(direction * accelerate);

                rb.linearVelocity = new Vector3
                (
                   Mathf.Clamp(rb.linearVelocity.x, -topSpeed, topSpeed),
                    Mathf.Clamp(rb.linearVelocity.y, -topSpeed, topSpeed),
                   Mathf.Clamp(rb.linearVelocity.z, -topSpeed, topSpeed)
                );

                Vector3 Direction = Camera.main.transform.forward;
                Direction.y = 0;

                transform.forward = Direction;
            }
        }

    }
    public void Movement(InputAction.CallbackContext ctx)
    {
        if (canMove)
        {         
            direction = transform.right * moveHorizontal + transform.forward * moveVertical;
            direction.y = 0;
        }
    }

    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = true;

        }
    }
}

