using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Grapple : MonoBehaviour
{
    [Header("Grapple Settings")]
    [Space(3f)]
    public LayerMask grappleable;
    public float maxGrappleDistance;
    [Tooltip("How far from the wall you stop after grappling")] public float grappleOffset;
    public float grappleDelay;
    [Space(4f)]
    public float grappleCooldown;
    private float grappleCDTimer;

    private bool _freeze;
    private bool _grappling;
    private Vector3 _grapplePoint;

    //public LineRenderer lr;
    public Animator rightHand;
    public FirstPersonCam _camController;
    private InputSystem_Actions _controls;


    void Start()
    {
        _controls = FindAnyObjectByType<TorsoMovement>()._controls;

        _controls.Player.Grapple.performed += ctx =>
        {
            StartGrapple();
        };
    }

    
    void Update()
    {
        if (grappleCDTimer > 0)
        {
            grappleCDTimer -= Time.deltaTime;
        }

        //if (_freeze)
        //{
        //    _rb.linearVelocity = Vector3.zero;
        //}
    }

    private void LateUpdate()
    {
        if (_grappling)
        {
            //lr.SetPosition(0, transform.position);
        }
    }

    public void StartGrapple()
    {      
        if (grappleCDTimer > 0) return;
        GameObject camera = _camController.gameObject;

        _grappling = true;
        //_freeze = true;

        rightHand.Play("StartGrapple", 0, 0f);
        RaycastHit hit;
        if (Physics.Raycast(transform.position, camera.transform.forward, out hit, maxGrappleDistance, grappleable))
        {
            _grapplePoint = hit.point;

            Invoke(nameof(ExecuteGrapple), grappleDelay);
        }
        else
        {
            _grapplePoint = camera.transform.position + camera.transform.forward * maxGrappleDistance;
            StopGrapple();
        }

        //lr.enabled = true;
        //lr.SetPosition(1, _grapplePoint);             
    }

    public void ExecuteGrapple()
    {
        StartCoroutine(DoGrapple());
    }

    public IEnumerator DoGrapple()
    {
        //_freeze = false;
        float time = 0;
        Vector3 startPos = transform.position;
        Vector3 endPos = _grapplePoint;
        while (Vector3.Distance(startPos, endPos) > grappleOffset) // i hate while loops :sob:
        {
            startPos = transform.position;
            time += Time.deltaTime;

            transform.position = Vector3.Lerp(startPos, endPos, time / 5);
            yield return null;
        }


        Invoke(nameof(StopGrapple), 0);
        yield return null;
    }

    public void StopGrapple()
    {
        _grappling = false;
        //_freeze = false;

        grappleCDTimer = grappleCooldown;

        //lr.enabled = false;
    }
}
