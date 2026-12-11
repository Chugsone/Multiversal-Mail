using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCam : MonoBehaviour
{
    [Header("Refs")]
    public Transform orientation;
    public Transform player, playerObj;

    public InputActionReference move;
    [Space]
    public float rotSpeed;

    Rigidbody rb;

    bool paused;

    private void Start()
    {
        rb = player.GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector3 viewDir = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);
        orientation.forward = viewDir.normalized;

        float h = move.action.ReadValue<Vector2>().x;
        float v = move.action.ReadValue<Vector2>().y;
        Vector3 inputDir = orientation.forward * v + orientation.right * h;

        if (inputDir != Vector3.zero)
            playerObj.forward = Vector3.Slerp(playerObj.forward, inputDir.normalized, Time.deltaTime * rotSpeed);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            paused = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

        }

    }
}
