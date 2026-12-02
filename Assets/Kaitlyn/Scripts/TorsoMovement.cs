using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Splines.Interpolators;

public class TorsoMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Space(3f)]
    public float walkSpeed = 5f;
    public float slopeLimit;

    public float gravityMult;
    private float gravity = -9.81f;

    private Rigidbody _rb;

    public bool canMove = true; //i might make this hidden later

    [Space(7f)]
    [Header("Ground Check Settings")]
    [Space(3f)]
    public float groundCheckDistance = 1.25f;
    public LayerMask groundLayer;

    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private Vector3 _groundCheckSize;
    private bool _isGrounded;
    private bool _isMovingDownSlope;

    [Space(7f)]
    [Header("Grab Settings")]
    [Space(3f)]

    [Tooltip("How far you can reach.")]public float grabRange;
    //public float maxGrabDistance;
    [Tooltip("The center of the held object. SHOULD BE CHILDED TO THE CAMERA.")] public Transform holdPos;
    private bool holdingObj;
    private GameObject heldObj;

    [Space(7f)]
    [Header("Climb Settings")]
    [Space(3f)]

    public LayerMask climbable;

    public float climbSpeed = 8f;

    [SerializeField] private float wallCheckRadius;
    [SerializeField] private float wallCheckOffset;
    private Vector3 wallCheckPos;
    public bool _isClimbing;

    [Space(7f)]
    public FirstPersonCam _camController;
    [HideInInspector]public InputSystem_Actions _controls; // ignore the green trus
    private Vector2 _moveInput;
    private Vector3 _movementVelocity;
    public Vector3 LastDirection { get; private set; }
    public Vector3 LookingDirection { get; private set; }

    Vector3 testr;

    private void Awake()
    {
        _controls = new InputSystem_Actions();
        _rb = GetComponent<Rigidbody>();
        LastDirection = transform.forward;


        _controls.Player.CamSwitch.performed += ctx =>
        {    
            _camController.CamSwitch();
        };

        #region Walking
        float deadzoneAngle = _camController.horizontalDeadzoneAngle;
        _controls.Player.Move.performed += ctx =>
        {
            if (!canMove) return;

            _moveInput = ctx.ReadValue<Vector2>();
            Quaternion camRotation = Quaternion.Euler(0f, _camController.transform.eulerAngles.y, 0f);
            transform.rotation = camRotation;
            _camController._resetXRotation = 0f;
            _camController.SetDefaultRotation();
            if (_isClimbing)
            {
                _camController.horizontalDeadzoneAngle = 50f;
            }
            else
            {
                _camController.horizontalDeadzoneAngle = 0f; //so when you look around while walking youll automatically rotate
            }
        };
        _controls.Player.Move.canceled += ctx =>
        {
            _moveInput = Vector2.zero;
            _rb.linearVelocity = Vector2.zero;

            if (_isClimbing)
            {
                _camController.horizontalDeadzoneAngle = 50f;
            }
            else
            {
                _camController.horizontalDeadzoneAngle = deadzoneAngle; //reset the deadzone angle when you stop moving
            }       
        };
        #endregion

        _controls.Player.Grab.performed += ctx =>
        {
            if (!_isClimbing)
            {
                Grab();
            }
        };
    }

    void OnEnable()
    {
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

    void Start()
    {
        heldObj = null;
    }
    
    void Update()
    {       
        if (_camController.IsFisrstPerson)
        {
            canMove = true;
        }
        else
        {
            canMove = false;
        }      

        if (_isClimbing)
        {
            _camController.horizontalDeadzoneAngle = 50f;
        }
    

        GameObject camera = _camController.gameObject;
        _camController._MouseInput = _controls.Player.Look.ReadValue<Vector2>();

        Vector3 up = transform.up;
        Vector3 forward = camera.transform.forward; // directions based off cam position :man_juggling:
        Vector3 right = camera.transform.right;

        up.Normalize();
        forward.Normalize();
        right.Normalize();

        if (holdingObj)
        {
            return;
        }

        Vector3 moveDirection;

        if (_isClimbing)
        {
            if (!Physics.Raycast(transform.position, LastDirection, out RaycastHit hit, wallCheckRadius + 1, climbable) && _isGrounded)
            {
                moveDirection = (forward * _moveInput.y) + (right * _moveInput.x);
            }
            else
            {
                moveDirection = (up * _moveInput.y) + (right * _moveInput.x);
            }
        }
        else
        {
            moveDirection = (forward * _moveInput.y) + (right * _moveInput.x);
        }

        #region direction

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            LastDirection = new Vector3(moveDirection.x, 0f, moveDirection.z);
        }

        LookingDirection = forward.normalized;
        #endregion

        _isMovingDownSlope = IsMovingDownSlope(moveDirection);
        Vector3 adjustedMoveDirection = AdjustMovementToSlope(moveDirection);


        if (_isClimbing)
        {
            moveDirection = moveDirection.normalized;
        }
        else
        {         
            adjustedMoveDirection = adjustedMoveDirection.normalized;
            adjustedMoveDirection.y = _movementVelocity.y;
        }


        if (_moveInput.magnitude > 0.01f)
        {
            if (_isClimbing)
            {
                _movementVelocity.x = moveDirection.x * (climbSpeed);
                _movementVelocity.z = moveDirection.z * (climbSpeed);
                _movementVelocity.y = moveDirection.y * (climbSpeed);
            }
            else
            {
                _movementVelocity.x = adjustedMoveDirection.x * (walkSpeed);
                _movementVelocity.z = adjustedMoveDirection.z * (walkSpeed);
            }

        }
        else
        {
            if (_isClimbing)
            {
                _movementVelocity.x = 0;
                _movementVelocity.z = 0;
                _movementVelocity.y = 0;
            }
            else
            {
                _movementVelocity.x = 0;
                _movementVelocity.z = 0;
            }     
        }

        Vector3 finalMovement = (_movementVelocity * Time.deltaTime);

        testr = moveDirection;

        _rb.linearVelocity = _movementVelocity;
    }

    private void FixedUpdate()
    {
        Vector3 forward = _camController.transform.forward;
        wallCheckPos = new Vector3(forward.x, 0,0);

        _isGrounded = Physics.CheckBox(_groundCheckPoint.position, _groundCheckSize / 2, _groundCheckPoint.rotation, groundLayer);
        _isClimbing = Physics.CheckSphere(transform.position + (wallCheckPos * wallCheckOffset), wallCheckRadius, climbable);


        if (_isGrounded && _movementVelocity.y < 0f)
        {
            _movementVelocity.y = -.15f;
        }
        else if (_isClimbing)
        {
            
        }
        else
        {
            _movementVelocity.y += gravity * (gravityMult * .5f) * Time.deltaTime;
        }



        if (holdingObj && heldObj != null)
        {
            heldObj.transform.position = holdPos.position;
        }
        else
        {
            holdingObj = false;
            heldObj = null;
        }
    }


    private Vector3 AdjustMovementToSlope(Vector3 inputDir)
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance, groundLayer))
        {
            float slopeAngle = Vector3.Angle(Vector3.up, hit.normal);
            if (slopeAngle <= slopeLimit)
            {
                return Vector3.ProjectOnPlane(inputDir, hit.normal).normalized;
            }
            else
            {
                return Vector3.zero;
            }
        }

        return inputDir;
    }

    public bool IsMovingDownSlope(Vector3 inputDir)
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance, groundLayer))
        {
            Vector3 groundNormal = hit.normal;

            if (Mathf.Approximately(groundNormal.y, 1f))
            {
                return false;
            }

            Vector3 downhillDirection = Vector3.ProjectOnPlane(Vector3.down, groundNormal).normalized;

            Vector3 moveDir = new Vector3(inputDir.x, 0, inputDir.z).normalized;

            float dotProduct = Vector3.Dot(moveDir, downhillDirection);

            return dotProduct > 0.05f;
        }
        return false;
    }

   

    public void Grab()
    {
        if (heldObj != null)
        {
            InteractableObject obj = heldObj.GetComponent<InteractableObject>();

            if (obj != null)
            {
                obj.affectedByPhysics = true;
                heldObj = null;
                obj.transform.position = holdPos.position;
                holdingObj = false;
            }
        }
        else
        {
            RaycastHit hit;
            if (Physics.Raycast(_camController.transform.position, LookingDirection, out hit, grabRange))
            {
                Debug.Log("gurt");
                if (hit.collider.CompareTag("Object"))
                {
                    InteractableObject obj = hit.collider.GetComponent<InteractableObject>();

                    if (obj != null)
                    {
                        obj.affectedByPhysics = false;
                        heldObj = obj.gameObject;
                        obj.transform.position = holdPos.position;
                        holdingObj = true;
                        Debug.Log("Grabbed: " + hit.collider.name);
                    }

                }
            }
            else
            {
                Debug.Log("bunk");
            }
        }
        
    }

    private void OnDrawGizmos()
    {
        Vector3 forward = _camController.transform.forward;
        Matrix4x4 originalMatrix = Gizmos.matrix;

        Gizmos.matrix = _groundCheckPoint.localToWorldMatrix;

        Gizmos.color = Color.green; //groundcheck
        Gizmos.DrawCube(Vector3.zero, _groundCheckSize);

        Gizmos.matrix = originalMatrix;

        Gizmos.color = Color.red; //groundcheck ray
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);

        Gizmos.color = Color.blue; //direction lines
        Gizmos.DrawLine(transform.position, transform.position + LastDirection * 2f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + LookingDirection * 2);

        Gizmos.color = Color.purple; // wallcheck
        Gizmos.DrawWireSphere(transform.position + (wallCheckPos * wallCheckOffset), wallCheckRadius);

        Gizmos.color = Color.peru; // wallcheck ray
        Gizmos.DrawLine(transform.position, transform.position + forward * wallCheckRadius);

        Gizmos.color = Color.honeydew; // grab ray
        Gizmos.DrawLine(_camController.transform.position, (_camController.transform.position + LookingDirection * grabRange));
    }
}