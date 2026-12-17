using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class kick : MonoBehaviour
{
    public GameObject kickhit;
    public float kickforce = 5;
    public Rigidbody rb;
    public float scale = 1;
    public bool CanAttack;
    public bool attacking;
    public Animator animator;
    [HideInInspector]public Vector3 lastDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CanAttack = true;
        
    }


    // Update is called once per frame
    void Update()
    {
        if (GetComponent<movement>().movementtttt.sqrMagnitude > 0.01f)
        {
            lastDirection = new Vector3(GetComponent<movement>().movementtttt.x, 0f, GetComponent<movement>().movementtttt.z);
        }
    }
    public void hit(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && CanAttack)
        {
            if (GetComponent<movement>().clamping == true)
            {
                animator.SetTrigger("Kick");
                Vector3 position = transform.position + lastDirection * 1.3f;
                position.y = transform.position.y;

                Vector3 rotation = Camera.main.transform.rotation.eulerAngles;
                rotation.x = 0;
                rotation.z = 0;


                GameObject hit = Instantiate(kickhit, position, Quaternion.Euler(rotation));
                hit.GetComponent<Hitbox>().isKickHitbox = true;
                hit.transform.SetParent(transform);
                hit.transform.localScale = new Vector3(scale, scale, scale);
                attacking = true;
                Debug.Log("M2");

                StartCoroutine(TimeTillReset());
            }
            else
            {
                animator.SetTrigger("Kick");
                Vector3 position = transform.position + Camera.main.transform.forward * 2;
                position.y = transform.position.y;

                Vector3 rotation = Camera.main.transform.rotation.eulerAngles;
                rotation.x = 0;
                rotation.z = 0;


                GameObject hit = Instantiate(kickhit, position, Quaternion.Euler(rotation));
                hit.transform.SetParent(transform);
                hit.transform.localScale = new Vector3(scale, scale, scale);
                attacking = true;
                Debug.Log("M1");

                StartCoroutine(TimeTillReset());
            }            
        }

    }
    IEnumerator TimeTillReset()
    {
        
        if (attacking == true)
        {
            CanAttack = false;
            yield return new WaitForSeconds(3);
            CanAttack = true;
        }
        attacking = false;
    }
}
