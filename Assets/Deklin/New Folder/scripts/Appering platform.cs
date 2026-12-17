using Unity.VisualScripting;
using UnityEngine;

public class Apperingplatform : MonoBehaviour
{
    [field: SerializeField] public bool platformOn { get; set; }
    [field: SerializeField] public bool invers { get; set; }

    public GameObject ThingThatWillBeGone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ThingThatWillBeGone.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (platformOn == true)
        {
            ThingThatWillBeGone.SetActive(true);
        }
        else
        {
            ThingThatWillBeGone.SetActive(false);
        }

        if (platformOn == true && invers == true)
        {
            ThingThatWillBeGone.SetActive(false);
        }
        else
        {
            ThingThatWillBeGone.SetActive(true);
        }
    }
}
