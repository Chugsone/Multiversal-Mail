using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public string nextScene;
    private bool portalEntered = false;
    public bool test;

    private HashSet<Collider> collidersInTrigger = new HashSet<Collider>();

    void Start()
    {
        
    }

    
    void Update()
    {
        CheckList();
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if (collidersInTrigger.Add(other))
        {
            CheckList();
        }
    }

    void OnTriggerExit(Collider collider)
    {
        if (collidersInTrigger.Remove(collider))
        {
            CheckList();
        }
    }

    void CheckList()
    {
        if (collidersInTrigger.Count == 0 || portalEntered)
        {
            return;
        }

        foreach (Collider collider in collidersInTrigger)
        {
            if (collider.CompareTag("Combined"))
            {
                Debug.Log("Player entered portal");

                if (test)
                {
                    portalEntered = true;
                    Debug.Log("awooga");
                }
                else
                {
                    portalEntered = true;
                    SceneManager.LoadScene(nextScene);

                    if(nextScene == "MainMenu")
                    {
                        Cutscene.gameComeplete = true;
                    }
                }
            }
            else
            {
                return;
            }
        }
    }


}
