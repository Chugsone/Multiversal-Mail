using UnityEngine;

public class Grab : MonoBehaviour
{
    //because big dek doesnt like everything script :pensive:

    [Header("Grab Settings")]
    [Space(3f)]

    [Tooltip("How far you can reach.")] 
    public float grabRange;

    [Tooltip("The center of the held object. SHOULD BE CHILDED TO THE CAMERA.")] 
    public Transform holdPos;

    [Tooltip("The center of the dropped object. SHOULD BE CHILDED TO THE CAMERA AND CENTERED. Do not put DropPos tag on this")] 
    public Transform dropPos;

    public bool holdingObj = false;
    [HideInInspector]public GameObject heldObj;
    private float origVertMinAngle;
    private float origGrappleCD;
    private float grappleCD;

    [SerializeField] private float lerpSpeed;

    public FirstPersonCam _camController;
    public Animator leftHand;
    private InputSystem_Actions _controls;
    [SerializeField]private TorsoMovement _torso;
    private Grapple _grapple;

    void Start()
    {
        _controls = FindAnyObjectByType<TorsoMovement>()._controls;
        _torso = FindAnyObjectByType<TorsoMovement>();
        _grapple = FindAnyObjectByType<Grapple>();

        heldObj = null;
        origVertMinAngle = _camController.verticalMinAngle;
        origGrappleCD = _grapple.grappleCooldown;
        grappleCD = _grapple.grappleCooldown * .17f;

        _controls.Player.Grab.performed += ctx =>
        {
            if (!_torso.isClimbing)
            {
                GrabObject();
            }
        };
    }

    
    void Update()
    {
        if (holdingObj)
        {
            _grapple.grappleCooldown = grappleCD;
        }
        else
        {
            _grapple.grappleCooldown = origGrappleCD;
        }

        if (holdingObj && heldObj != null)
        {
            _camController.verticalMinAngle = 40f;
            leftHand.SetBool("Holding", true);
        }
        else
        {
            _camController.verticalMinAngle = origVertMinAngle;
            leftHand.SetBool("Holding", false);
        }
    }

    void FixedUpdate()
    {
        if (holdingObj && heldObj != null)
        {
            heldObj.transform.position = Vector3.Lerp(heldObj.transform.position, holdPos.position, lerpSpeed * Time.fixedDeltaTime);
        }
        else
        {
            holdingObj = false;
            heldObj = null;
        }
    }

    public void GrabObject()
    {
        if (heldObj != null)
        {
            InteractableObject obj = heldObj.GetComponent<InteractableObject>();
            RaycastHit bunk;

            if (obj != null)
            {
                if (Physics.Raycast(_camController.transform.position, _torso.LookingDirection, out bunk, grabRange + 1))
                {
                    Debug.Log("grunk");
                    if (bunk.collider.CompareTag("DropPos"))
                    {
                        obj.held = false;
                        heldObj = null;
                        obj.transform.position = bunk.collider.transform.position;
                        holdingObj = false;

                    }
                }
                else
                {
                    obj.held = false;
                    heldObj = null;
                    obj.transform.position = dropPos.position;
                    holdingObj = false;
                }
            }


        }
        else
        {
            RaycastHit hit;
            if (Physics.Raycast(_camController.transform.position, _torso.LookingDirection, out hit, grabRange))
            {
                if (hit.collider.CompareTag("Object"))
                {
                    InteractableObject obj = hit.collider.GetComponent<InteractableObject>();

                    if (obj != null)
                    {
                        obj.held = true;
                        heldObj = obj.gameObject;
                        obj.transform.position = holdPos.position;
                        holdingObj = true;
                        Debug.Log("Grabbed: " + hit.collider.name);
                    }

                }
            }
            else
            {
                Debug.Log("misssed you bum");
            }
        }

    }

    private void OnDrawGizmos()
    {

        Gizmos.color = Color.honeydew; // grab ray
        Gizmos.DrawLine(_camController.transform.position, (_camController.transform.position + _torso.LookingDirection * grabRange));

        Gizmos.color = Color.pink; // drop ray
        Gizmos.DrawLine(_camController.transform.position, (_camController.transform.position + _torso.LookingDirection * (grabRange + 1)));
    }
}
