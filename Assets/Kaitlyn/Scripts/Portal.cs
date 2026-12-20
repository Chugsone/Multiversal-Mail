using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public string nextScene;


    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Combined"))
        {
            Debug.Log("Player entered portal");
            
            SceneManager.LoadScene(nextScene);
        }
    }
}
