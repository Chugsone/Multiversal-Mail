using UnityEngine;

public class PlatformTriggerZones : MonoBehaviour
{
    public GameObject TorsoParent;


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
            if (TorsoParent != null && collider.CompareTag("Torso"))
            {
                collider.transform.SetParent(TorsoParent.transform);
            }
            else
            {
                collider.transform.SetParent(null);
            }
        }
    }
}
