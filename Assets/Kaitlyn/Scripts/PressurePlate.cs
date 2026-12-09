using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PressurePlate : MonoBehaviour
{
    //this script goes on the hitbox for the pressure plate

    [Tooltip("If false this will be triggered by the player.")]
    public bool triggredByObject;
    public bool needsSpecificObject;
    public GameObject specificObject;

    [Tooltip("Should be used for bools. Make sure target bool is public and is a property (has {get, set} after it).")]
    public UnityEvent onTriggered;
    public UnityEvent onUntriggered;

    private HashSet<Collider> collidersInTrigger = new HashSet<Collider>();

    void OnTriggerEnter(Collider collider)
    {
        if(collidersInTrigger.Add(collider))
        {
            HandleEnter(collider);
        }       
    }

    void OnTriggerExit(Collider collider)
    {
        if(collidersInTrigger.Remove(collider))
        {
            HandleExit(collider);
        }
    }

    void FixedUpdate()
    {
        collidersInTrigger.RemoveWhere(collider =>
        {
            if (collider == null || !collider.gameObject.activeInHierarchy || !collider.enabled)
            {
                HandleExit(collider);
                return true;
            }
            return false;
        });
    }

    void HandleEnter(Collider collider)
    {
        if (collider.CompareTag("Object") && triggredByObject)
        {
            if (needsSpecificObject)
            {
                if(collider.gameObject == specificObject)
                {
                    Triggered();
                }
                else
                {
                    return;
                }
            }
            else
            {
                Triggered();
            }
        }
        else if ((collider.CompareTag("Torso") || collider.CompareTag("Legs")) && !triggredByObject)
        {
            Triggered();
        }
        else
        {
            return;
        }
    }

    void HandleExit(Collider collider)
    {
        if (collider.CompareTag("Object") && triggredByObject)
        {
            if (needsSpecificObject)
            {
                if (collider.gameObject == specificObject)
                {
                    Untriggered();
                }
                else
                {
                    return;
                }
            } 
            else
            {
                Untriggered();
            }
        }
        else if ((collider.CompareTag("Torso") || collider.CompareTag("Legs")) && !triggredByObject)
        {
            Untriggered();
        }
        else
        {
            return;
        }
    }

    //make sure target bool is public and is a property (has {get, set} after it)
    public void Triggered()
    {
        Debug.Log("running out of funny ideas");
        onTriggered?.Invoke();
    }

    public void Untriggered()
    {

        onUntriggered?.Invoke();
    }
}
