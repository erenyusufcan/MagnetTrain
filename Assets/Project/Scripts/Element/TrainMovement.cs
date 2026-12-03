using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class TrainMovement : MonoBehaviour
{
    public GameDirector gameDirector;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float rotationSpeed = 540f;
    private float _speedMultiplier = 1f; 

    private CollectableSlots _collectableSlots;
    private Rigidbody2D rb;
    private Vector2 joystickMoveInput;
    private Vector2 keyboardMoveInput;


    private void Awake()
    {
        _collectableSlots = GetComponent<CollectableSlots>();   
        rb = GetComponent<Rigidbody2D>();

        if (moveAction == null || moveAction.action == null)
        {
            Debug.LogError(
                "TrainMovement: Inspector'dan Move Action baðlanmalý.",
                this
            );

            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Enable();
        }
    }

    private void Update()
    {
        if (gameDirector.gameState != GameState.Playing)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        //Joystick Input
        TakeJoyStickInput();
       
        //Keyboard Input
        TakeKeyboardInput();
    }

    private void FixedUpdate()
    {
        if (gameDirector.gameState != GameState.Playing)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        Vector2 moveInput = keyboardMoveInput.magnitude >= 0.1f
            ? keyboardMoveInput
            : joystickMoveInput;

        // Hareket
        rb.velocity = moveInput * moveSpeed * _speedMultiplier;

        // Girdi yoksa son baktýðý yönü koru.
        if (moveInput.sqrMagnitude < 0.0001f)
            return;

        // Hareket yönünü açýya çevir.
        float targetAngle =
            Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg - 90f;

        // Hedef açýya kontrollü þekilde dön.
        float nextAngle = Mathf.MoveTowardsAngle(
            rb.rotation,
            targetAngle,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(nextAngle);
    }
    private void TakeJoyStickInput()
    {
        joystickMoveInput = moveAction.action.ReadValue<Vector2>();
        joystickMoveInput = Vector2.ClampMagnitude(joystickMoveInput, 1f);
    }

    private void TakeKeyboardInput()
    {
        var vertical = Input.GetAxisRaw("Vertical");
        var horizontal = Input.GetAxisRaw("Horizontal");
        keyboardMoveInput = new Vector2(horizontal, vertical);
        keyboardMoveInput = Vector2.ClampMagnitude(keyboardMoveInput, 1f);
    }

    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Disable();
        }

        joystickMoveInput = Vector2.zero;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }

    public void SetFullSlotCount(int fullSlotCount)
    {
       _speedMultiplier = 1f - (fullSlotCount * 0.1f); 
       _speedMultiplier = Mathf.Clamp(_speedMultiplier, 0.2f, 1f);
    }

    public void RestartTrain()
    {
        rb.velocity = Vector2.zero;
        rb.rotation = 0f;
        transform.position = new Vector3(0f, -3.5f, 0f);
        _speedMultiplier = 1f;
        _collectableSlots.ClearAllSlots();
    }
}