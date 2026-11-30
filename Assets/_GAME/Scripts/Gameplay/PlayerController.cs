using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.81f; // Schwerkraft, der auf den Spieler wirkt m/s2
    public float jumpHeight = 3f; // Sprunghöhe in meter des Spielers beim Sprung

    private Vector3 velocity = Vector3.zero; // Geschwindigkeit des Spielers

    private Vector2 moveInput = Vector2.zero;
    private CharacterController characterController;

    private Transform camTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        camTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = new Vector3(moveInput.x * Time.deltaTime * speed, 0f, moveInput.y * Time.deltaTime * speed);

        move = Quaternion.Euler(0f, camTransform.eulerAngles.y, 0f) * move;

        //transform.position = transform.position + move;
        characterController.Move(move);


        if (move != Vector3.zero)
        {
            transform.forward = move;
        }

        // GRAVITY

        velocity.y = velocity.y + gravity * Time.deltaTime; // Berechne die neue vertikale Geschwindigkeit
        
        characterController.Move(velocity * Time.deltaTime);
    }

    public void Move(InputAction.CallbackContext context)
    {
        //Debug.Log("Move: " + context.ReadValue<Vector2>());
        moveInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        
        if (context.performed && characterController.isGrounded)
        {
            velocity.y = Mathf.Sqrt (gravity *jumpHeight * -2f);
        }

    }
}
