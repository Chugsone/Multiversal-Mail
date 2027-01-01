using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class FirstPersonCam : MonoBehaviour
{
    [Header("Target Refs")]
    [Space(3f)]
    public Transform playerBody;   
    public Transform firstPersonCam;
    [Space(5f)]
    public CinemachineCamera firstPerson;
    public CinemachineCamera sideScroller;

    [Header("<size=12>Cam Switch</size>")]
    [Space(3f)]
    public TorsoMovement torso;
    public GameObject torsoAnims;
    public Image crosshair;
    public Grab grab;
    public Grapple grapple;
    [Space(3f)]
    public movement legs;
    public dash dash;
    public kick kick;

    private CinemachineBrain brain;
    [Space(5f)]

    [Header("Camera Settings")]
    [Space(3f)]
    [Range(1f, 100f)]
    public float verticalMouseSensitivity = 10f;
    [Range(1f, 100f)]
    public float horizontalMouseSensitivity = 10f;

    [Space(3f)]
    [Tooltip("How far to the left or right you can look before the player's body turns.")]
    public float horizontalDeadzoneAngle = 80f;
    [Tooltip("How far down you can look.")]
    public float verticalMinAngle = 56f;
    [Tooltip("How far up you can look.")]
    public float verticalMaxAngle = 90f;

    [Space(4f)]
    public bool isLocked;
    public bool isFirstPerson; 

    private float _yRotation = 0f; // left and right
    private float _xRotation = 0f; // up and down
    [HideInInspector] public float _resetXRotation = 0f;
    [HideInInspector] public Vector2 _MouseInput;

    void Awake()
    {
        brain = Camera.main.gameObject.GetComponent<CinemachineBrain>();

        torso = GameObject.FindGameObjectWithTag("Torso").GetComponent<TorsoMovement>();
        
        legs = GameObject.FindGameObjectWithTag("Legs").GetComponent<movement>();
        
    }

    void Start()
    {
        this.enabled = true;

        grapple = torso.GetComponent<Grapple>();
        grab = torso.GetComponent<Grab>();


        dash = legs.GetComponent<dash>();
        kick = legs.GetComponent<kick>();

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        if (isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        _xRotation = playerBody.eulerAngles.y;

        if (firstPerson != null && sideScroller != null)
        {
            if (CinemachineCore.IsLive(firstPerson))
            {
                isFirstPerson = true;

                crosshair.enabled = true;
                torsoAnims.SetActive(true);
                grab.enabled = true;
                grapple.enabled = true;

                legs.canMove = false;
                dash.enabled = false;
                kick.enabled = false;
                if (legs.turnaroundSprite != null)
                {
                    legs.turnaroundSprite.turnaround = true;
                }

            }
            else if (CinemachineCore.IsLive(sideScroller))
            {
                isFirstPerson = false;

                crosshair.enabled = false;
                torsoAnims.SetActive(false);
                grab.enabled = false;
                grapple.enabled = false;

                legs.canMove = true;
                dash.enabled = true;
                kick.enabled = true;
                if (legs.turnaroundSprite != null)
                {
                    legs.turnaroundSprite.turnaround = false;
                }
            }
        }

        
    }


    void Update()
    {
        if (firstPerson != null && sideScroller != null)
        {
            if (CinemachineCore.IsLive(firstPerson))
            {
                isFirstPerson = true;
            }
            else if (CinemachineCore.IsLive(sideScroller))
            {
                isFirstPerson = false;
            }
        }
        if (isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (playerBody == null || firstPersonCam == null) return;

        if (grab != null && grab.inGame) return;

        float mouseX = _MouseInput.x * horizontalMouseSensitivity * Time.deltaTime;
        float mouseY = _MouseInput.y * verticalMouseSensitivity * Time.deltaTime;

        //cause 3d sucks ahh x is up and down and y is left and right
        _yRotation -= mouseY;
        _xRotation += mouseX;
        _yRotation = Mathf.Clamp(_yRotation, -verticalMaxAngle, verticalMinAngle);

        float currentAngle = Mathf.Clamp(playerBody.rotation.eulerAngles.y, -horizontalDeadzoneAngle, horizontalDeadzoneAngle);
        if (torso.isClimbing)
        {
            _xRotation = Mathf.Clamp(_xRotation, -horizontalDeadzoneAngle, horizontalDeadzoneAngle);
        }
        else
        {
            if (_xRotation > horizontalDeadzoneAngle)
            {
                float excessRotation = _xRotation - horizontalDeadzoneAngle;
                playerBody.Rotate(Vector3.up, excessRotation);
                _xRotation = horizontalDeadzoneAngle;
            }
            else if (_xRotation < -horizontalDeadzoneAngle)
            {
                float excessRotation = _xRotation + horizontalDeadzoneAngle;
                playerBody.Rotate(Vector3.up, excessRotation);
                _xRotation = -horizontalDeadzoneAngle;
            }
        }      

        firstPersonCam.localRotation = Quaternion.Euler(_yRotation, _xRotation, 0f);
    }

    public void CamSwitch()
    {
        if(torso == null || legs == null)
        {
            torso = FindAnyObjectByType<TorsoMovement>();
            grab = torso.GetComponent<Grab>();
            grapple = torso.GetComponent<Grapple>();

            legs = FindAnyObjectByType<movement>();
            dash = legs.GetComponent<dash>();
            kick = legs.GetComponent<kick>();

        }

        if(grab == null || !grab && grab.inGame) return;
        StartCoroutine(SwitchCam());        
    }

    public IEnumerator SwitchCam()
    {
        if (firstPerson != null && sideScroller != null)
        {
            if (CinemachineCore.IsLive(firstPerson))
            {
                firstPerson.Priority = 0;
                sideScroller.Priority = 10;

                torso.canMove = false;

                #region Legs
                legs.canMove = true;
                dash.enabled = true;
                kick.enabled = true;

                if (legs.turnaroundSprite != null)
                {
                    legs.turnaroundSprite.turnaround = false;
                }
                #endregion

                #region Torso

                if (torso.nonactiveTorsoSprite != null)
                    torso.nonactiveTorsoSprite.SetActive(true);

                if (crosshair != null)
                {
                    crosshair.enabled = false;
                }
                if (torsoAnims != null)
                {
                    torsoAnims.SetActive(false);
                }
                grab.enabled = false;
                grapple.enabled = false;
                #endregion
            }
            else if (CinemachineCore.IsLive(sideScroller))
            {
                firstPerson.Priority = 10;
                sideScroller.Priority = 0;

                legs.canMove = false;

                yield return new WaitForEndOfFrame();
                yield return new WaitUntil(() => !brain.IsBlending);

                #region Legs               
                dash.enabled = false;
                kick.enabled = false;

                if (legs.turnaroundSprite != null)
                {
                    legs.turnaroundSprite.turnaround = true;
                }
                #endregion

                #region Torso
                torso.canMove = true;

                if (torso.nonactiveTorsoSprite != null)
                    torso.nonactiveTorsoSprite.SetActive(false);

                if (crosshair != null)
                {
                    crosshair.enabled = true;
                }
                if (torsoAnims != null)
                {
                    torsoAnims.SetActive(true);
                }
                grab.enabled = true;
                grapple.enabled = true;
                #endregion
            }
        }
    }

    public void SetDefaultRotation()
    {
        if (playerBody != null)
        {
            _xRotation = _resetXRotation;
        }
    }
}
