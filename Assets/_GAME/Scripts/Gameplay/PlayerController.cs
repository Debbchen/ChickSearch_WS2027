using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 0.01f;

    private Vector2 moveInput = Vector2.zero;
    private CharacterController characterController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = new Vector3(moveInput.x * Time.deltaTime * speed, 0f, moveInput.y * Time.deltaTime * speed);

        //transform.position = transform.position + move;
        characterController.Move(move);
    }

    public void Move(InputAction.CallbackContext context)
    {
        //Debug.Log("Move: " + context.ReadValue<Vector2>());
        moveInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        //Debug.Log("Jump: " + context.performed);
    }
}
