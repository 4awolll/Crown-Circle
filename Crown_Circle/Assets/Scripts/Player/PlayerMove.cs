using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private InputActionReference moveAction;

    [Header("이동 설정")]
    [SerializeField] private float baseMoveSpeed = 6f;
    [SerializeField] private float minMoveSpeed = 2f;

    [Header("설정")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private float _speedMultiplier = 1f;

    public float CurrentSpeed => Mathf.Max(minMoveSpeed, baseMoveSpeed * _speedMultiplier);


    ////////////////////// - 라이프 사이클 - //////////////////////

    private void OnEnable()
    {
        if(moveAction != null)
        {
            moveAction.action.Enable();
            moveAction.action.performed += OnMove;
            moveAction.action.canceled  += OnMove;

        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.performed -= OnMove;
            moveAction.action.canceled  -= OnMove;
            moveAction.action.Disable();
        }
    }

    private void FixedUpdate()
    {
        if (_moveInput.sqrMagnitude <= 0.0001f) return;

        Vector2 nextPos = _rb.position + _moveInput * (CurrentSpeed * Time.fixedDeltaTime);
        _rb.MovePosition(nextPos);
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.ClampMagnitude(context.ReadValue<Vector2>(), 1f);

        if (spriteRenderer != null && Mathf.Abs(_moveInput.x) > 0.01f)
        {
            spriteRenderer.flipX = _moveInput.x < 0f;
        }
    }

    ////////////////////// - 속도 - //////////////////////

    public void SetSpeedMultiplier(float multiplier)
    {
        _speedMultiplier = Mathf.Max(0f, multiplier);
    }
}
