using UnityEngine;

public class MovingPlatformLeftToRight : MonoBehaviour
{
    public bool SideToSide;
    public bool ForwordToBack;
    public bool DiagnalToBack;
    [field: SerializeField] public bool PlatformMove { get; set; }
    public float TravalmaxX = 10;
    [field: SerializeField] public float TravalfrequencyX { get; set; }
    private float originalX; 
    private float originalZ;
    public float TravalmaxZ = 10;
    [field: SerializeField] public float TravalfrequencyZ { get; set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalX = transform.position.y;
        //PlatformMove = true;
        originalZ = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if(PlatformMove == false)
        {
           return;
        }

        if (DiagnalToBack == true)
        {
            float x = Mathf.Sin(Time.time * TravalfrequencyX) * TravalmaxX + originalX;
            float y = transform.position.y;
            float z = Mathf.Sin(Time.time * TravalfrequencyZ) * TravalmaxZ + originalZ;
            transform.position = new Vector3(x, y, z);
        }
        if (SideToSide == true)
        {
            float x = Mathf.Sin(Time.time * TravalfrequencyX) * TravalmaxX + originalX;
            float y = transform.position.y;
            float z = transform.position.z;
            transform.position = new Vector3(x, y, z);
        }
        if (ForwordToBack == true)
        {
            float x = transform.position.x;
            float y = transform.position.y;
            float z = Mathf.Sin(Time.time * TravalfrequencyZ) * TravalmaxZ + originalZ;
            transform.position = new Vector3(x, y, z);
        }
    }
}
