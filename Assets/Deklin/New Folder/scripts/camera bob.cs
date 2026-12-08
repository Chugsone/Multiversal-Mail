using UnityEngine;

public class camerabob : MonoBehaviour
{
    public float hightmax = 0.5f;
    public float hightfrequency = 3f;
    private float originalY;

    public GameObject Cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Cam)
        {
            float x = transform.position.x;
            float y = Mathf.Sin(Time.time * hightfrequency) * hightmax + originalY;
            float z = transform.position.z;
            transform.position = new Vector3(x, y, z);
        }
    }
}
