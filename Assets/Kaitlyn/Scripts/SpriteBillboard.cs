using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private bool freezeXZAxis = true;
    [SerializeField] private bool isUI = false;

    void Start()
    {

    }

    void Update()
    {
        if (isUI)
        {
            if (freezeXZAxis)
            {
                transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);
            }
            else
            {
                transform.localRotation = Camera.main.transform.rotation;
            }
        }
        else
        {
            if (freezeXZAxis)
            {
                transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);
            }
            else
            {
                transform.rotation = Camera.main.transform.rotation;
            }
        }      
    }    
}
