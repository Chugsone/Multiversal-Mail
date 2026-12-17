using System.Collections;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public bool isKickHitbox = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (isKickHitbox)
        {
            StartCoroutine(DoKick(GetComponentInParent<kick>()));
        }
        else
        {
            Destroy(gameObject, 0.8f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator DoKick(kick kick)
    {
        Collider[] hits = Physics.OverlapBox(transform.position, transform.localScale / 2, transform.rotation);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Object"))
            {
                hit.GetComponent<Rigidbody>().AddForce(kick.lastDirection * (kick.kickforce * 10), ForceMode.Impulse);
            }
        }

        yield return new WaitForSeconds(0.8f);

        Destroy(gameObject);
    }
}
