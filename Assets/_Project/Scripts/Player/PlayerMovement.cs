using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float baseMoveSpeed = 5f;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 lastMoveDirection = Vector2.right;

    private float bonusMoveSpeed = 0f;

    public Vector2 MoveInput => moveInput;
    public Vector2 LastMoveDirection => lastMoveDirection;
    public float CurrentMoveSpeed => baseMoveSpeed + bonusMoveSpeed + permanentMoveSpeedBonus;
    private float permanentMoveSpeedBonus = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();

        if (moveInput.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = moveInput.normalized;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * CurrentMoveSpeed;
    }

    public void SetBonusMoveSpeed(float value)
    {
        bonusMoveSpeed = value;
    }

    public void SetPermanentMoveSpeedBonus(float value)
    {
        permanentMoveSpeedBonus = value;
    }

    public void SetBaseMoveSpeed(float value)
    {
        baseMoveSpeed = value;
    }
}