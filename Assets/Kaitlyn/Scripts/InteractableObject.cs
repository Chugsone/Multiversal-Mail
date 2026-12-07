 using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public bool held = false;
    private bool affectedByPhysics = true;

    public LayerMask groundLayer;

    [Tooltip("Make sure the Gizmo only bearly sticks out below the object.")]public float groundCheckDistance;
    private bool _isGrounded;

    private float gravityMult;
    private float gravity = -9.81f;

    private Rigidbody rb;
    private Collider col;
    private TorsoMovement tm;

    private Vector3 velocity;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        rb = GetComponent<Rigidbody>();
        tm = FindAnyObjectByType<TorsoMovement>();
        col = GetComponent<Collider>();

        gravityMult = tm.gravityMult;
    }

    
    void Update()
    {
        if(held)
        {
            affectedByPhysics = false;
            col.enabled = false;
        }
        else
        {
            affectedByPhysics = true;
            col.enabled = true;
        }
    }

    private void FixedUpdate()
    {
        _isGrounded = Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance, groundLayer);

        if (affectedByPhysics)
        {
            if (_isGrounded)
            {
                velocity.y = -.15f;
            }
            else
            {
                velocity.y += gravity * (gravityMult * .5f) * Time.deltaTime;
            }

            rb.linearVelocity = velocity;
        }
        else
        {
           rb.linearVelocity = Vector3.zero;
        }
    }

    public void ButtonTest()
    {
        
        animator.Play("Test");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red; //groundcheck ray
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}

