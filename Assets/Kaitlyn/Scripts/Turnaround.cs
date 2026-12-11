using System.Collections.Generic;
using UnityEngine;

public class Turnaround : MonoBehaviour
{
    public Transform torso;
    public float angleTest;
    [Tooltip("there should be 8 in order: front, front-right, right, back-right, back, back-left, left")]public List<Sprite> turnaroundSprites;
    public Animator legAnims;

    void Start()
    {
        
    }

    
    void Update()
    {
        angleTest = FindAngle();
        ImCooked(angleTest);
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
    void ImCooked(float angle)
    {
        if (angle >= -112.5 && angle < -67.7) // front
        {
            Debug.Log("front");
        }
        else if (angle >= -67.7 && angle < -22.5) // up-right
        {
            Debug.Log("up-right");
        }
        else if (angle >= -22.5 && angle < 22.5) //right 
        {
            Debug.Log("right");
        }
        else if (angle >= 22.5 && angle < 67.7) // back-right
        {
            Debug.Log("back-right");
        }
        else if (angle >= 67.7 && angle < 112.5) // back
        {
            Debug.Log("back");
        }
        else if (angle >= 112.5 && angle < 157.5) // back-left
        {
            Debug.Log("back-left");
        }
        else if (angle >= -157.5 && angle < 157.5) // up-left 
        {
            Debug.Log("up-left");
        }       
        else //left
        {
            Debug.Log("left");
        }
    }
}
