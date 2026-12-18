using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public InputActionAsset inputActions;
    public CharacterController playerCharacterController;

    private InputAction playerMoveAction;
    private InputAction playerJumpAction;
    private InputAction playerSprintAction;

    [SerializeField] private Transform playerCamera;
    [SerializeField] private Animator animator;

    private bool raycastIsGrounded;
    private bool jumped;


    private Vector2 playerMoveAmount;

    private float walkSpeed = 5.0f;
    private float sprintSpeed = 10.0f;
    private float playerRotateDampening = 0.1f;
    private float turnSmoothingVelocity;

    private float verticalVelocity = 0f;
    private float gravity = -9.8f;
    private float jumpHeight = 5.0f;

    private Vector2 playerInputs;



    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        Cursor.visible = false;

        playerMoveAction = InputSystem.actions.FindAction("Move");
        playerJumpAction = InputSystem.actions.FindAction("Jump");
        playerSprintAction = InputSystem.actions.FindAction("Sprint");
    }

    private void Update()
    {
       playerMoveAmount = playerMoveAction.ReadValue<Vector2>(); // gives vector to value of player movements 
       playerInputs = playerMoveAction.ReadValue<Vector2>();

       animator.SetFloat("X", playerInputs.x);
       animator.SetFloat("Y", playerInputs.y);

        GetIsGrounded();
       Debug.DrawRay(transform.position, Vector3.down * 0.5f, Color.red);

       
       PlayerMoveAndRotate();
       Jump();

       // Debug.Log(playerInputs);
    }

    private bool GetIsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.5f, LayerMask.GetMask("Ground"));
    }

    private void PlayerMoveAndRotate()
    {
        Vector3 playerDirection = new Vector3(playerMoveAmount.x, 0f, playerMoveAmount.y).normalized; 
        Vector3 verticalMove = new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime;

        if(playerDirection.magnitude >= 0.1f) //slightest of input, do the following
        {
            float targetAngle = Mathf.Atan2(playerDirection.x, playerDirection.z) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;
            float smoothTargetAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothingVelocity, playerRotateDampening);

            transform.rotation = Quaternion.Euler(0f, smoothTargetAngle, 0f);

            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            if (playerDirection.magnitude >= 0.1f && !playerSprintAction.IsPressed())
            {
                playerCharacterController.Move(moveDirection.normalized * walkSpeed * Time.deltaTime + verticalMove);
            }
            else
            {
                playerCharacterController.Move(moveDirection.normalized * sprintSpeed * Time.deltaTime + verticalMove);
            }
        }
        else
        {
            playerCharacterController.Move(verticalMove);
        }

    }
    private void Jump()
    {
        if(playerCharacterController.isGrounded)
        {
            verticalVelocity = -1f; 

            if(playerJumpAction.WasPressedThisFrame())
            {
                verticalVelocity = jumpHeight;
                animator.SetTrigger("Jump");
               // Debug.Log("Player Jumped");
            }

        }

        if (GetIsGrounded())
        {
            //Debug.Log("I'm touching the ground");
            animator.SetTrigger("Land");

        }
        else if (!GetIsGrounded() && verticalVelocity < 0)
        {
           // Debug.Log("Not on ground");
            animator.SetBool("isFalling",GetIsGrounded());
        }
        verticalVelocity += gravity * Time.deltaTime;
    }
    
}
