using Unity.Cinemachine;
using UnityEngine;

public class camerabob : MonoBehaviour
{
    public float hightmax = 0.5f;
    public float hightfrequency = 3f;

    public CinemachinePositionComposer cm;
    public GameObject Cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Cam && FindAnyObjectByType<movement>().moving == true)
        {
            float y = Mathf.Sin(Time.time * hightfrequency) * hightmax;
            cm.TargetOffset.y = y;
        }
    }
}
