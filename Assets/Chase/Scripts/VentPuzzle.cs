using UnityEngine;

using UnityEngine.UI;
public class VentPuzzle : MonoBehaviour
{
    public GameObject backgroundImage;   
    private int clickCount = 0;

    public void ButtonClicked()
    {
        gameObject.SetActive(false);

        clickCount++;

        if (clickCount >= 4)
        {
            backgroundImage.SetActive(false);
        }
    }
}
