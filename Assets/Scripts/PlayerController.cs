using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public float speed = 5f;
    public float gravity = -20f;

    public KeyCode scaleKey = KeyCode.E;

    public KeyCode keyboardJumpingKey = KeyCode.Space;
    public KeyCode gamepadJumpingKey = KeyCode.Joystick1Button0;
    public float targetJumpHeight = 3f;

    public Transform visual;

    CharacterController controller;
    Vector3 velocity;


    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = (transform.right * h + transform.forward * v) * speed;

        controller.Move(move * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (velocity.y < 0f) //we dont want it to be floating in the air
        {
            velocity.y += gravity * 2.5f * Time.deltaTime;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }
        controller.Move(velocity * Time.deltaTime);

        if (controller.isGrounded && (Input.GetKeyDown(keyboardJumpingKey) || Input.GetKeyDown(gamepadJumpingKey)))
        {
            velocity.y = Mathf.Sqrt(2f * targetJumpHeight * -gravity);
        }

    }

}
