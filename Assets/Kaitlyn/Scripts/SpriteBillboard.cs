using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private bool freezeXZAxis = true;

    public bool turnaround;
    public Transform torso;
    public float angleTest;

    void Start()
    {

    }

    void Update()
    {
        if (freezeXZAxis)
        {
            transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);
        }
        else
        {
            transform.rotation = Camera.main.transform.rotation;
        }

        if (turnaround)
        {
            angleTest = FindAngle();
        }
    }

    float FindAngle() // didnt work typ- 
    {
        if (torso == null) return 0;

        Vector3 directionToTarget = transform.position - torso.position;

        directionToTarget.y = 0;

        float angle = Vector3.SignedAngle(transform.forward, directionToTarget, Vector3.up);

        return angle;
    }
}
