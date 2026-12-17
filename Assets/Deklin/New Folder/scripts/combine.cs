using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class combine : MonoBehaviour
{
    public GameObject hitbox;
    public GameObject combined;
    public GameObject torso;
    public GameObject legs;
    public bool areLegs;
    public bool areTorso;

    public Transform combineBoxSpawnPos;
    private HashSet<Collider> collidersInTrigger = new HashSet<Collider>();
    private bool hasLegs;
    private bool hasTorso;
    private bool hascombined;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    // Update is called once per frame
    void Update()
    {
        if (CompareTag("Torso"))
        {
            areTorso = true;
        }
        if (CompareTag("Legs"))
        {
            areLegs = true;
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collidersInTrigger.Add(collider)) // returns true if the collider was not already in the set
        {
            CheckList();
        }

        //if (collider.CompareTag("Combine Sensor"))
        //{
        //    if (CompareTag("Torso") || CompareTag("Legs"))
        //    {
        //        torso.SetActive(false);
        //        legs.SetActive(false);
        //        combined.SetActive(true);

        //        Debug.Log(collider.name + " collided with " + name);
        //    }
        //}
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collidersInTrigger.Remove(collider))
        {
            CheckList();
        }
    }


    public void fullbody(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Vector3 position = transform.position; //+ Camera.main.transform.forward * 2
            position.y = transform.position.y;

            Vector3 rotation = Vector3.zero;


            GameObject hit = Instantiate(hitbox, position, Quaternion.Euler(rotation));
            Debug.Log("combine");

            if (!torso && !legs)
            {
                Vector3 positionCombine = transform.position;
                positionCombine.y = transform.position.y;

                Vector3 rotationCombine = Vector3.zero;
                rotationCombine.x = 0;
                rotationCombine.z = 0;

                combined.transform.SetPositionAndRotation(positionCombine, Quaternion.Euler(rotationCombine));
                Debug.Log("combine");
            }
        }
    }

    void CheckList()
    {
        if (collidersInTrigger.Count == 0)
        {
            hasTorso = false;
            hasLegs = false;
            return;
        }

        foreach (Collider collider in collidersInTrigger)
        {
            if (collider.CompareTag("Torso"))
            {
                hasTorso = true;
            }
            else if (collider.CompareTag("Legs"))
            {
                hasLegs = true;
            }
            else
            {
                return;
            }
        }

        if (hasTorso && hasLegs && !hascombined)
        {
            AutoCombine();
        }
    }

    public void AutoCombine()
    {
        Vector3 position = transform.position;
        position.y = transform.position.y;

        Vector3 rotation = Vector3.zero;


        GameObject hit = Instantiate(hitbox, combineBoxSpawnPos.position, Quaternion.Euler(rotation));
        Debug.Log("combine");

        if (torso && legs)
        {
            Debug.Log("gurt");
            Vector3 positionCombine = transform.position;
            positionCombine.y = transform.position.y + .4f;

            Vector3 rotationCombine = Vector3.zero;

            //GameObject newConk = Instantiate(combined, positionCombine, Quaternion.Euler(rotationCombine));
            //newConk.transform.SetPositionAndRotation(positionCombine, Quaternion.Euler(rotationCombine));
            combined.transform.SetPositionAndRotation(positionCombine, Quaternion.Euler(rotationCombine));

            torso.SetActive(false);
            legs.SetActive(false);
            combined.SetActive(true);
            //newConk.SetActive(true);

            FirstPersonCam camController = GameObject.FindAnyObjectByType<FirstPersonCam>();

            //movement combineMove = newConk.GetComponent<movement>();
            movement combineMove = combined.GetComponent<movement>();
            //PlayerInput combineInput = newConk.GetComponent<PlayerInput>();
            PlayerInput combineInput = combined.GetComponent<PlayerInput>();

            movement legsMove = legs.GetComponent<movement>();
            PlayerInput legInput = legs.GetComponent<PlayerInput>();
            kick kick = legs.GetComponent<kick>();
            dash dash = legs.GetComponent<dash>();

            TorsoMovement torsoMove = torso.GetComponent<TorsoMovement>();
            Grab grab = torso.GetComponent<Grab>();
            Grapple grapple = torso.GetComponent<Grapple>();

            camController.crosshair.enabled = false;
            camController.torsoAnims.SetActive(false);
            legInput.DeactivateInput();
            combineInput.ActivateInput();
            combineMove.canMove = true;

            hascombined = true;
        }
    }
}
