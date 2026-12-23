using UnityEditor.Build.Content;
using UnityEngine;

public class Tile : MonoBehaviour
{
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private int tileId;
    private Color colour;

    public void Init(GameManager gameManager, int tileId, Color colour)
    {
        this.gameManager = gameManager;
        this.tileId = tileId;
        this.colour = colour;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (gameManager.tileFlash)
        {
            TurnOff();
        }
        else
        {
            TurnOn();
        }
    }

    public void TurnOff()
    {
        spriteRenderer.color = colour * 0.4f;
    }

    public void TurnOn()
    {
        spriteRenderer.color = colour;
    }

    public void PlayAnimation()
    {
        animator.SetTrigger("jump");
    }

    private void OnMouseDown()
    {
        //Debug.Log("clicking bruh");
       gameManager.PlayLightAndTone(tileId);
    }
}
