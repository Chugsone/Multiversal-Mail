using UnityEngine;

public class Pedestal : MonoBehaviour
{
    
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Object"))
        {

        }
        else if (collider.CompareTag("Player"))
        {

        }
    }
}
