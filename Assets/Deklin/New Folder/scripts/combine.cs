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
    public void fullbody(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Vector3 position = transform.position + Camera.main.transform.forward * 2;
            position.y = transform.position.y;

            Vector3 rotation = Camera.main.transform.rotation.eulerAngles;
            rotation.x = 0;
            rotation.z = 0;


            GameObject hit = Instantiate(hitbox, position, Quaternion.Euler(rotation));
            Debug.Log("combine");

            if (!torso && !legs)
            {
                Vector3 positionCombine = transform.position + Camera.main.transform.forward * 2;
                positionCombine.y = transform.position.y;

                Vector3 rotationCombine = Camera.main.transform.rotation.eulerAngles;
                rotationCombine.x = 0;
                rotationCombine.z = 0;

                combined.transform.SetPositionAndRotation(positionCombine, Quaternion.Euler(rotationCombine));
                Debug.Log("combine");
            }
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Combine Sensor"))
        {
            if (CompareTag("Torso") || CompareTag("Legs"))
            {
                torso.SetActive(false);
                legs.SetActive(false);
                combined.SetActive(true);

                Debug.Log(collider.name + " collided with " + name);
            }
        }
    }
}
