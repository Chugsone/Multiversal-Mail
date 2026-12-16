using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class dash : MonoBehaviour
{
    public bool candash = true;
    public bool dashing;
    public float dashSpeed = 600f;
    public float dashcooldowntime = 18f;
    public float hitwall = 3f;
    public GameObject player;
    public Rigidbody rb;
    public ParticleSystem Funnalpartical;
    public Animator animator;
    public AudioSource dashSound;
    private Vector3 lastDirection;
    public Animator thruster;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        thruster.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<movement>().movementtttt.sqrMagnitude > 0.01f)
        {
            lastDirection = new Vector3(GetComponent<movement>().movementtttt.x, 0f, GetComponent<movement>().movementtttt.z);
        }
   
    }
    public void dodash(InputAction.CallbackContext ctx)
    {
        if (thruster)
        {
            if (animator.GetComponent<SpriteRenderer>().flipX == false)
            {
                thruster.transform.localPosition = new Vector3(-0.16f, thruster.transform.localPosition.y, thruster.transform.localPosition.z);
            }
            else
            {
                thruster.transform.localPosition = new Vector3(0.16f, thruster.transform.localPosition.y, thruster.transform.localPosition.z);
            }

            thruster.GetComponent<SpriteRenderer>().flipX = animator.GetComponent<SpriteRenderer>().flipX;
        }
        if (candash == true && ctx.performed && GetComponent<movement>().IsGrounded == false)
        {
            Vector3 dashDirection;
            dashSound.Play();
            thruster.gameObject.SetActive(true);
            if (GetComponent<movement>().clamping == true)
            {
              
                dashing = true;
                thruster.SetTrigger("thruster on");
               
                animator.SetBool("Dashing", true);
                dashDirection = lastDirection;
                dashDirection.y = 0;
                if (dashing)
                {
                    
                    Funnalpartical.Emit(20);                  

                    Vector3 position = transform.position + Camera.main.transform.forward * 2;
                    position.y = transform.position.y;

                    Vector3 rotation = Camera.main.transform.rotation.eulerAngles;
                    rotation.x = 0;
                    rotation.z = 0;
                   
                }
            }
            else
            {
                dashing = true;
                animator.SetBool("Dashing", true);
                dashDirection = Camera.main.transform.forward;
                dashDirection.y = 0;
                if (dashing)
                {
                  
                    Funnalpartical.Emit(20);

                    Vector3 position = transform.position + Camera.main.transform.forward * 2;
                    position.y = transform.position.y;

                    Vector3 rotation = Camera.main.transform.rotation.eulerAngles;
                    rotation.x = 0;
                    rotation.z = 0;
                }
            }
                

            rb.AddForce(dashDirection * dashSpeed, ForceMode.VelocityChange);
            dashing = true;
            StartCoroutine(movementWallCooldown());
           
            StartCoroutine(dashcooldown());

            dashDirection.x = 10;
            dashDirection.z = 10;

        }
    }
    IEnumerator dashcooldown()
    {
        dashing = false;
        candash = false;

        yield return new WaitForSeconds(.5f);
        thruster.gameObject.SetActive(false);
        yield return new WaitForSeconds((dashcooldowntime - .5f) /2);
        animator.SetBool("Dashing", false);
        yield return new WaitForSeconds((dashcooldowntime - .5f) / 2);

        candash = true;
    }
    IEnumerator movementWallCooldown()
    {
        
        GetComponent<movement>().MovementSwitch = false;

        yield return new WaitForSeconds(0.50f);
        
        

        dashing = false;
        GetComponent<movement>().MovementSwitch = true;
        yield return new WaitForSeconds(0.50f);
        

    }
}
   
 