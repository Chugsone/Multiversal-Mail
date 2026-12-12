using System.Collections.Generic;
using UnityEngine;

public class Turnaround : MonoBehaviour
{
    public Transform torso;
    public float angleTest;

    public bool turnaround;
    public SpriteRenderer spriteRenderer;
    [Tooltip("there should be 8 in order: front, front-right, right, back-right, back, back-left, front-left, left")] // 2,1,8,7,6,5,3,4 if you go off image names
    public List<Sprite> turnaroundSprites;
    public Animator legAnims;

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    
    void Update()
    {
        if (turnaround)
        {
            legAnims.enabled = false;
            ImCooked(angleTest);
        }
        else
        {
            legAnims.enabled = true;
        }

        angleTest = FindAngle();

    }

    float FindAngle() 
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
        Sprite spriteToSet;

        if (angle >= -112.5 && angle < -67.7) // front
        {
            if (spriteRenderer.flipX)
            {
                spriteToSet = turnaroundSprites[4];
            }
            else
            {
                spriteToSet = turnaroundSprites[0];
            }

        }
        else if (angle >= -67.7 && angle < -22.5) // up-right
        {
            if (spriteRenderer.flipX)
            {
                spriteToSet = turnaroundSprites[3];
            }
            else
            {
                spriteToSet = turnaroundSprites[1];
            }           
        }
        else if (angle >= -22.5 && angle < 22.5) //right 
        {
            spriteToSet = turnaroundSprites[2];
        }
        else if (angle >= 22.5 && angle < 67.7) // back-right
        {
            if (spriteRenderer.flipX)
            {
                spriteToSet = turnaroundSprites[1];
            }
            else
            {
                spriteToSet = turnaroundSprites[3];
            }         
        }
        else if (angle >= 67.7 && angle < 112.5) // back
        {
            if (spriteRenderer.flipX)
            {
                spriteToSet = turnaroundSprites[0];
            }
            else
            {
                spriteToSet = turnaroundSprites[4];
            }           
        }
        else if (angle >= 112.5 && angle < 157.5) // back-left
        {
            if (spriteRenderer.flipX)
            {
                spriteToSet = turnaroundSprites[6];
            }
            else
            {
                spriteToSet = turnaroundSprites[5];
            }       
        }
        else if (angle >= -157.5 && angle < 157.5) // up-left 
        {
            if (spriteRenderer.flipX)
            {
                spriteToSet = turnaroundSprites[5];
            }
            else
            {
                spriteToSet = turnaroundSprites[6];
            }
        }       
        else //left
        {
            spriteToSet = turnaroundSprites[7];
        }

        if (spriteToSet == spriteRenderer.sprite) return;

        spriteRenderer.sprite = spriteToSet;
    }
}
