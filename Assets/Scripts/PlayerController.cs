using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Camera settings
    public Camera mainCamera;
    public float cameraDistance = 6f;
    public float cameraHeight = 0.5f;
    public Vector3 cameraOffset = new Vector3(.3f, 0f, 0f);
    public float cameraSensitivity = 2f;
    public float cameraMinY = -30f;
    public float cameraMaxY = 60f;

 // Movement settings
    public float speed = 5f;
    public float gravity = -20f;

// control settings
    public KeyCode scaleKey = KeyCode.E;

    public KeyCode keyboardJumpingKey = KeyCode.Space;
    public KeyCode gamepadJumpingKey = KeyCode.Joystick1Button0;
    public float targetJumpHeight = 3f;

    public Transform visual;

// privet
    CharacterController controller;
    Vector3 velocity;
    
    float cameraRotationX = 0f;
    float cameraRotationY = 0f;


    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleCameraRotation();
        HandleMovement();
        HandleJumping();
        UpdateCameraPosition();
    }
    
    void HandleCameraRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * cameraSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * cameraSensitivity;
        
        cameraRotationX += mouseX;
        cameraRotationY -= mouseY;
        cameraRotationY = Mathf.Clamp(cameraRotationY, cameraMinY, cameraMaxY);
    }
    
    void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        
        Vector3 cameraForward = mainCamera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();
        
        Vector3 cameraRight = mainCamera.transform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();
        
        Vector3 move = (cameraRight * h + cameraForward * v) * speed;
        controller.Move(move * Time.deltaTime);
        
        if (move.magnitude > 0.1f && visual != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            visual.rotation = Quaternion.Slerp(visual.rotation, targetRotation, 10f * Time.deltaTime);
        }
        
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (velocity.y < 0f)
        {
            velocity.y += gravity * 2.5f * Time.deltaTime;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }
        controller.Move(velocity * Time.deltaTime);
    }
    
    void HandleJumping()
    {
        if (controller.isGrounded && (Input.GetKeyDown(keyboardJumpingKey) || Input.GetKeyDown(gamepadJumpingKey)))
        {
            velocity.y = Mathf.Sqrt(2f * targetJumpHeight * -gravity);
        }
    }
    
    void UpdateCameraPosition()
    {
        if (mainCamera == null) return;
        
        Quaternion rotation = Quaternion.Euler(cameraRotationY, cameraRotationX, 0f);
        Vector3 offset = rotation * new Vector3(cameraOffset.x, cameraHeight + cameraOffset.y, -cameraDistance + cameraOffset.z);
        Vector3 lookAtPoint = transform.position + rotation * cameraOffset + Vector3.up * cameraHeight;
        
        mainCamera.transform.position = transform.position + offset;
        mainCamera.transform.LookAt(lookAtPoint);
    }

}
