using UnityEngine;

public class PlatformTriggerZones : MonoBehaviour
{
    
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Torso") || collider.CompareTag("Legs"))
        {
            collider.transform.SetParent(this.transform);
        }
    }

    void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Torso") || collider.CompareTag("Legs"))
        {
            collider.transform.SetParent(null);
        }
    }
}
