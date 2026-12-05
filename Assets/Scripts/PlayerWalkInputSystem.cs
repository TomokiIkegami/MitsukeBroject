using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerWalkInputSystem : MonoBehaviour
{
    public float walkSpeed = 5.0f;
    public float sprintSpeed = 9.0f;
    public float lookSensitivity = 0.15f;
    public float touchLookSensitivity = 0.2f;
    public float gravity = -9.81f;

    [Header("Mobile UI Buttons (Optional)")]
    public HoldButton forwardButton;
    public HoldButton backButton;
    public HoldButton leftButton;
    public HoldButton rightButton;

    private CharacterController controller;
    private Transform cameraTransform;
    private InputSystem_Actions inputActions;

    private float verticalVelocity = 0.0f;
    private float pitch = 0.0f;
    private int activeLookTouchId = -1;

    private bool IsTouchDevice => Touchscreen.current != null || Application.isMobilePlatform;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = GetComponentInChildren<Camera>().transform;
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();

        if (!IsTouchDevice)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void OnDisable()
    {
        inputActions.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // 1. 視点操作（PC/マウス + スマホの移動ボタン以外のタッチ）
        Vector2 lookDelta = inputActions.Player.Look.ReadValue<Vector2>() * lookSensitivity;
        lookDelta += GetTouchLookDelta();

        transform.Rotate(Vector3.up * lookDelta.x);
        pitch -= lookDelta.y;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // 2. 水平移動（Move + スマホUIボタン）
        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        if (forwardButton != null && forwardButton.IsHeld) moveInput.y += 1f;
        if (backButton != null && backButton.IsHeld) moveInput.y -= 1f;
        if (rightButton != null && rightButton.IsHeld) moveInput.x += 1f;
        if (leftButton != null && leftButton.IsHeld) moveInput.x -= 1f;

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        bool isSprinting = inputActions.Player.Sprint.IsPressed();
        float speed = isSprinting ? sprintSpeed : walkSpeed;

        // 3. 重力
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(move * speed * Time.deltaTime + Vector3.up * verticalVelocity * Time.deltaTime);

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private bool IsTouchOnMoveButton(int touchId)
    {
        return (forwardButton != null && forwardButton.IsHeld && forwardButton.ActivePointerId == touchId) ||
               (backButton != null && backButton.IsHeld && backButton.ActivePointerId == touchId) ||
               (leftButton != null && leftButton.IsHeld && leftButton.ActivePointerId == touchId) ||
               (rightButton != null && rightButton.IsHeld && rightButton.ActivePointerId == touchId);
    }

    private Vector2 GetTouchLookDelta()
    {
        if (Touchscreen.current == null) return Vector2.zero;

        Vector2 deltaSum = Vector2.zero;

        foreach (var touch in Touchscreen.current.touches)
        {
            int id = touch.touchId.ReadValue();
            var phase = touch.phase.ReadValue();

            if (phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(id);
                if (!overUi && !IsTouchOnMoveButton(id) && activeLookTouchId == -1)
                {
                    activeLookTouchId = id;
                }
            }

            if (id == activeLookTouchId)
            {
                if (phase == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    deltaSum += touch.delta.ReadValue() * touchLookSensitivity;
                }
                else if (phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled)
                {
                    activeLookTouchId = -1;
                }
            }
        }

        return deltaSum;
    }
}