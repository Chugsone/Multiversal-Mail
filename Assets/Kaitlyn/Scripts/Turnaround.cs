using UnityEngine;

public class Turnaround : MonoBehaviour
{
    public Transform torso;
    public float angleTest;

    void Start()
    {
        
    }

    
    void Update()
    {
        angleTest = FindAngle();
    }

    float FindAngle() // didnt work typ- 
    {
        if (torso == null) return 0;

        Vector3 directionToTarget = transform.position - torso.position;

        directionToTarget.y = 0;

        float angle = Vector3.SignedAngle(transform.forward, directionToTarget, Vector3.up);

        return angle;
    }

    //find angle 
    //90 = behind
    //-90 = front
    //180(and -180) = left (from behind pov)
    //0 = right (from behind pov)
    //gonna have to do some gator shi bruh im so cooked i hate math

}
