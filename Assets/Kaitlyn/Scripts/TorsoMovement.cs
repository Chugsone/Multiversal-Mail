using System;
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
    [Header("Climb Settings")]
    [Space(3f)]

    public LayerMask climbable;

    public float climbSpeed = 8f;

    [SerializeField] private float wallCheckRadius;
    [SerializeField] private float wallCheckOffset;
    private Vector3 wallCheckPos;
    public bool isClimbing;

    [Space(7f)]
    public FirstPersonCam _camController;
    public Animator leftHand;
    public Animator rightHand;
    public GameObject nonactiveTorsoSprite;
    private Grab _grab;
    [HideInInspector]public InputSystem_Actions _controls; // ignore the green trus
    private Vector2 _moveInput;
    private Vector3 _movementVelocity;
    public Vector3 LastDirection { get; private set; }
    public Vector3 LookingDirection { get; private set; }

    Vector3 testr;

    private event EventHandler<EventArgs> onWallExit;

    private void Awake()
    {
        _controls = new InputSystem_Actions();
        _rb = GetComponent<Rigidbody>();
        _grab = GetComponent<Grab>();
        LastDirection = transform.forward;


        _controls.Player.CamSwitch.performed += _ =>
        {    
            _camController.CamSwitch();
        };

        #region Walking
        float deadzoneAngle = _camController.horizontalDeadzoneAngle;
        _controls.Player.Move.performed += ctx =>
        {
            if (!canMove) return;
            if(_grab.holdingObj)return;

            _moveInput = ctx.ReadValue<Vector2>();
            Quaternion camRotation = Quaternion.Euler(0f, _camController.transform.eulerAngles.y, 0f);
            transform.rotation = camRotation;
            _camController._resetXRotation = 0f;
            _camController.SetDefaultRotation();
            if (isClimbing)
            {
                _camController.horizontalDeadzoneAngle = 45f;

                leftHand.SetBool("Climbing", true);
                rightHand.SetBool("Climbing", true);

                leftHand.SetBool("Walled", false);
                rightHand.SetBool("Walled", false);
            }
            else
            {
                _camController.horizontalDeadzoneAngle = 0f; //so when you look around while walking youll automatically rotate

                leftHand.SetBool("Walking", true);
                rightHand.SetBool("Walking", true);


                leftHand.SetBool("Climbing", false);
                rightHand.SetBool("Climbing", false);

                leftHand.SetBool("Walled", false);
                rightHand.SetBool("Walled", false);
            }
        };
        _controls.Player.Move.canceled += ctx =>
        {
            _moveInput = Vector2.zero;
            _rb.linearVelocity = Vector2.zero;

            if (isClimbing)
            {
                _camController.horizontalDeadzoneAngle = 45f;

                leftHand.SetBool("Walking", false);
                rightHand.SetBool("Walking", false);

                leftHand.SetBool("Walled", true);
                rightHand.SetBool("Walled", true);
            }
            else
            {
                _camController.horizontalDeadzoneAngle = deadzoneAngle; //reset the deadzone angle when you stop moving

                leftHand.SetBool("Walking", false);
                rightHand.SetBool("Walking", false);

                leftHand.SetBool("Walled", false);
                rightHand.SetBool("Walled", false);
            }       
        };
        #endregion       
    }

    void OnEnable()
    {
        _controls.Enable();

        onWallExit += TorsoMovement_onWallExit;
    }

    private void OnDisable()
    {
        _controls.Disable();

        onWallExit -= TorsoMovement_onWallExit;
    }

    private void TorsoMovement_onWallExit(object sender, EventArgs e)
    {
        float y = 0;

        _rb.linearVelocity = new(_rb.linearVelocity.x, y, _rb.linearVelocity.z);
        _movementVelocity.y *= 0.3f;
    }

    void Start()
    {
        if (nonactiveTorsoSprite != null)
            nonactiveTorsoSprite.SetActive(false);
    }
    
    void Update()
    {       
        if (_camController.isFirstPerson)
        {
            canMove = true;
            if (nonactiveTorsoSprite != null)
                nonactiveTorsoSprite.SetActive(false);
        }
        else
        {
            canMove = false;
            if (nonactiveTorsoSprite != null)
                nonactiveTorsoSprite.SetActive(true);
        }      

        if (isClimbing)
        {
            _camController.horizontalDeadzoneAngle = 45f;
        }

        GameObject camera = _camController.gameObject;
        _camController._MouseInput = _controls.Player.Look.ReadValue<Vector2>();

        Vector3 up = transform.up;
        Vector3 forward = camera.transform.forward; // directions based off cam position :man_juggling:
        Vector3 right = camera.transform.right;

        up.Normalize();
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection;

        if (isClimbing)
        {
            if (!Physics.Raycast(transform.position, LastDirection, out RaycastHit hit, wallCheckRadius + 1, climbable) && _isGrounded)
            {
                moveDirection = (forward * _moveInput.y) + (right * _moveInput.x);
            }
            else
            {
                moveDirection = (up * _moveInput.y) + (right * _moveInput.x);
            }

            if(moveDirection.sqrMagnitude > 0.01f)
            {
                leftHand.SetBool("Climbing", true);
                rightHand.SetBool("Climbing", true);

                leftHand.SetBool("Walking", false);
                rightHand.SetBool("Walking", false);
            }
            else
            {
                leftHand.SetBool("Climbing", false);
                rightHand.SetBool("Climbing", false);
            }
        }
        else
        {
            moveDirection = (forward * _moveInput.y) + (right * _moveInput.x);

            if (moveDirection.sqrMagnitude > 0.01f)
            {
                leftHand.SetBool("Walking", true);
                rightHand.SetBool("Walking", true);
                leftHand.SetBool("Climbing", false);
                rightHand.SetBool("Climbing", false);
            }
            else
            {
                leftHand.SetBool("Walking", false);
                rightHand.SetBool("Walking", false);
            }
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


        if (isClimbing)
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
            if (isClimbing)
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
            if (isClimbing)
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
        bool isNowClimbing = Physics.CheckSphere(transform.position + (wallCheckPos * wallCheckOffset), wallCheckRadius, climbable);

        if (_grab.holdingObj)
        {
            isNowClimbing = false;
        }

        if (isClimbing && !isNowClimbing)
        {
            onWallExit.Invoke(this, new());
        }

        isClimbing = isNowClimbing;

        if (_isGrounded && _movementVelocity.y < 0f)
        {
            _movementVelocity.y = -.15f;
        }
        else if (isClimbing)
        {
            
        }
        else
        {
            _movementVelocity.y += gravity * (gravityMult * .5f) * Time.deltaTime;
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
    }
}