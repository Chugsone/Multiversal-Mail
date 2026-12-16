using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    public float accelerate = 200f;
    public bool canMove;

    public GameObject camera;
    public bool camOn;

    public float topSpeed = 14;
    public Rigidbody rb;

    public bool IsGrounded;
    public bool canjump;
    public float jumpforce = 10f;

    public bool clamping;
    [Tooltip("If true only move along Z-axis, if false, the X-axis.")]
    public bool clampedX; // clamping x makes you walk with w and s

    public bool MovementSwitch;
    public bool Running;
    public bool Walk;
    public Vector3 movementtttt;
    private float moveHorizontal;
    public bool moving;
    private float moveVertical;
    public GameObject camControl;
    public CinemachineCamera sideScrollerCam;
    public Animator animator;
    public Turnaround turnaroundSprite;
    private Vector3 lastDirection;
    public AudioSource walkSound;
    public float timeTillSound =0.4f;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MovementSwitch = true;
       rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        canMove = true;
        camOn = true;
        camControl = FindAnyObjectByType<FirstPersonCam>().gameObject;
        turnaroundSprite = GetComponentInChildren<Turnaround>();

        if (camControl.GetComponent<FirstPersonCam>().isFirstPerson)
        {
            canMove = false;
            if (turnaroundSprite != null)
            {
                turnaroundSprite.turnaround = true;
            }
        }
        else
        {
            canMove = true;
            if (turnaroundSprite != null)
            {
                turnaroundSprite.turnaround = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (moving == true)
        {
            timeTillSound -= Time.deltaTime;

            if (timeTillSound < 0 && IsGrounded == true && walkSound !=null)
            {
                walkSound.Play();
                timeTillSound = 0.4f;
            }
            
        } 
        

        
       

        //if (camOn == false && camera != null)
        //{
        //    camera.SetActive(false);
        //}
        //else 
        //{
        //    camera.SetActive(true);
        //}

        if(canMove == true)
        {
            if (GetComponent<movement>().movementtttt.sqrMagnitude > 0.01f)
            {
                lastDirection = new Vector3(GetComponent<movement>().movementtttt.x, 0f, GetComponent<movement>().movementtttt.z);
            }

            #region Animator Stuff
            if (clampedX)
            {
                if(lastDirection.z > 0)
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

            if (IsGrounded)
            {
                animator.SetBool("isGrounded", true);
            }
            else
            {
                animator.SetBool("isGrounded", false);
            }

            if (movementtttt.sqrMagnitude > 0.01f)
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
                    movementtttt.x = 0;

                    sideScrollerCam.transform.rotation = Quaternion.Euler(1.5f, -90, 0);
                 
                    animator.transform.rotation = Quaternion.Euler(0, -90, 0);
                }
                else
                {
                    movementtttt.z = 0;

                    sideScrollerCam.transform.rotation = Quaternion.Euler(1.5f, 0, 0);
                
                    animator.transform.rotation = Quaternion.Euler(0, 0, 0);
                }

                rb.AddForce(movementtttt * accelerate);
               
                rb.linearVelocity = new Vector3
                (
                   Mathf.Clamp(rb.linearVelocity.x, -topSpeed, topSpeed),
                    Mathf.Clamp(rb.linearVelocity.y, -topSpeed, topSpeed),
                   Mathf.Clamp(rb.linearVelocity.z, -topSpeed, topSpeed)
                );
            }
            else
            {
                rb.AddForce(movementtttt * accelerate);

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
        if (canMove == true)
        {
            if (MovementSwitch == true)
            {
                moving = true;
                moveHorizontal = ctx.ReadValue<Vector2>().x;
                moveVertical = ctx.ReadValue<Vector2>().y;
                if(moveHorizontal == 0 && moveVertical == 0)
                {
                    moving = false;
                }

                movementtttt = transform.right * moveHorizontal + transform.forward * moveVertical;
                movementtttt.y = 0;

            }
            
        }
       
       
    }
    public void jump (InputAction.CallbackContext ctx)
    {
        if(IsGrounded == true && canMove==true && ctx.performed) 
        {
            animator.SetTrigger("Jump");
            rb.AddForce(Vector3.up * jumpforce, ForceMode.Impulse);
            IsGrounded = false;
            StartCoroutine(canjumpcooldown());
        }
    } 
    public void RunningTillNot(InputAction.CallbackContext ctx)
    {
        if(canMove== true)
        {
            if (ctx.performed)
            {
                Running = true;
                Walk = false;

            }
            else
            {
                Walk = true;
                Running = false;
            }
            if (Running == true)
            {
                topSpeed = 20;
            }
            else if (IsGrounded == false)
            {
                topSpeed = 17;
            }
            if (Walk == true)
            {
                topSpeed = 14;
            }
            else if (IsGrounded == false)
            {
                topSpeed = 12;
            }

        }
       
    }
    //IEnumerator walksounds()
    //{
    //    yield return new WaitForSeconds(1);
    //    walkSound.Play();
    //}
    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = true;

        }
    }
    IEnumerator canjumpcooldown()
    {
        canjump = false;
        yield return new WaitForSeconds(1f);
        canjump = true;
    }
}
