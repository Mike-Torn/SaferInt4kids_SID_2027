using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(CharacterController))]
public class PlayerControllerHeadBob : MonoBehaviour
{
    [SerializeField] public float WalkSpeed = 5.5f;
    [SerializeField] private float RunSpeed = 9.0f;

    [SerializeField] private float JumpForce = 8.0f;
    [SerializeField] private float Gravity = 20.0f;

    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90f;

    private Camera mainCamera;
    private CharacterController characterController;

    private InputAction moveInput;
    private InputAction runInput;
    private InputAction jumpInput;
    private bool jumped = false;

    private float currentMoveSpeed = 0.0f;
    private Vector3 moveDirection = Vector3.zero;
    private float lookAngle = 0.0f;

    //blowjob (headbob) variables
    [SerializeField] private float BlowJobFrequency = 10f;
    [SerializeField] private float BlowJobAmplX = 0.05f;
    [SerializeField] private float BlowJobAmplY = 0.03f;
    [SerializeField] private float BlowJobReturnSpeed = 8.0f;

    private Vector3 defaultCameraLocalPos;
    private float BlowJobTimer = 0.0f;

    private void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Sprint");

        jumpInput = InputSystem.actions.FindAction("Jump");
        jumpInput.started += Jumped;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMoveSpeed = WalkSpeed;

        defaultCameraLocalPos = mainCamera.transform.localPosition; //the camera normal pos
    }

    private void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

        if (!characterController.isGrounded)
        {
            jumped = false;
        }

        currentMoveSpeed = runInput.IsPressed() ? RunSpeed : WalkSpeed;
        HandleMovement(moveVector);
        HandleLooking(mouseDelta);

        HandleBlowJob(moveVector);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = (jumped && characterController.isGrounded) ? JumpForce : oldY;

        if (!characterController.isGrounded)
        {
            moveDirection.y -= Gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);

    }

    private void Jumped(InputAction.CallbackContext _)
    {
        jumped = true;

    }

    private void HandleLooking(Vector2 mouseDelta)
    {
        lookAngle += -mouseDelta.y * LookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle, -LookAngleLimit, LookAngleLimit);

        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * LookSensitivity, 0);
    }

    private void HandleBlowJob(Vector2 moveVector)
    {
        bool isMoving = moveInput.IsPressed() && moveVector.sqrMagnitude > 0.01f;

        if (characterController.isGrounded && isMoving)
        {
            float speedMultiplier = runInput.IsPressed() ? (RunSpeed / WalkSpeed) : 1.0f;
            BlowJobTimer += Time.deltaTime * BlowJobFrequency * speedMultiplier;

            float targetX = Mathf.Cos(BlowJobTimer * 0.5f) * BlowJobAmplX;
            float targetY = Mathf.Abs(Mathf.Sin(BlowJobTimer)) * BlowJobAmplY;

            Vector3 targetPos = defaultCameraLocalPos + new Vector3(targetX, targetY, 0.0f);
            mainCamera.transform.localPosition = Vector3.Lerp
                (mainCamera.transform.localPosition, targetPos, Time.deltaTime * BlowJobReturnSpeed);
        }
        else
        {
            BlowJobTimer = 0.0f;
            mainCamera.transform.localPosition = Vector3.Lerp
                (mainCamera.transform.localPosition, defaultCameraLocalPos, Time.deltaTime * BlowJobReturnSpeed);
            if ((mainCamera.transform.localPosition - defaultCameraLocalPos).sqrMagnitude < 0.00001f)
            {
                mainCamera.transform.localPosition = defaultCameraLocalPos;
            }
        }
    }
}
