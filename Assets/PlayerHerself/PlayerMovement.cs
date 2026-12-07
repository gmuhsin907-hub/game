using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;
    public float DefrunSpeed = 12f;

    public float FuckingwalkSpeed = 0f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;
    [SerializeField] private float pushForce = 2f;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;

    private float walkSpeed;

    private float runSpeed;
    private CharacterController characterController;

    private bool canMove = true;

    void Start()
    {
        runSpeed = DefrunSpeed;
        walkSpeed = FuckingwalkSpeed;
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float curSpeedX = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpPower;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.T))
        {
            
        }

        if (Input.GetKey(KeyCode.C) && canMove)
        {
            characterController.height = crouchHeight;
            walkSpeed = crouchSpeed;
            runSpeed = crouchSpeed;

        }
        else
        {
            characterController.height = defaultHeight;
            walkSpeed = FuckingwalkSpeed;
            runSpeed = DefrunSpeed;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody hitRigidbody = hit.rigidbody;


       // Debug.Log(hit.collider.name);


        if (hitRigidbody == null || hitRigidbody.isKinematic)
        {
            return;
        }

        Vector3 pushDirection = -hit.normal;
       // pushDirection.y = 0f;

        Vector3 horizontalVelocity = characterController.velocity;
        horizontalVelocity.y = 0f;

        if (pushDirection.sqrMagnitude < 0.0001f || horizontalVelocity.sqrMagnitude < 0.0001f)
        {
            return;
        }


        float impactSpeed = Mathf.Max(
        0f,
        Vector3.Dot(characterController.velocity, pushDirection));

        if (impactSpeed > 0.1f)
        {
            hitRigidbody.AddForceAtPosition(
            pushDirection * impactSpeed * pushForce,
            hit.point,
            ForceMode.Force);
        }
    }

 
}