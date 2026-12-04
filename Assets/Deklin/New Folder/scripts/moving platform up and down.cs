using UnityEngine;

public class movingplatformupanddown : MonoBehaviour
{
    [field: SerializeField] public bool PlatformMove { get; set; }
    public float hightmax = 10;
    public float hightfrequency = 10;
    private float originalY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalY = transform.position.y;
        //PlatformMove = true; 
    }

    // Update is called once per frame
    void Update()
    {
        if (PlatformMove == false)
        {
            return;
        }

        float x = transform.position.x;
        float y = Mathf.Sin(Time.time * hightfrequency) * hightmax + originalY;
        float z = transform.position.z;
        transform.position = new Vector3(x, y, z);
       
    }
}
