using UnityEngine;

public enum UnitRole
{
    Vanguard, // 전위 (기사, 창병 -> 원 외곽 둘레)
    Ranged    // 후위 (궁수 -> 원 내부 채움)
}

public abstract class Unit : MonoBehaviour
{
    [Header("공통 스탯")]
    [SerializeField] protected float maxHp = 30f;
    [SerializeField] protected float moveSpeed = 7f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackRange = 1.2f;
    [SerializeField] protected float attackCooldown = 1f;

    [Header("비주얼")]
    [SerializeField] protected SpriteRenderer spriteRenderer;

    protected float CurrentHp;
    protected Vector3 TargetSlotPosition;
    protected Circle OwnerCircle;

    public abstract UnitRole Role { get; }
    public float CurrentRadius { get; private set; }

    protected virtual void Awake()
    {
        CurrentHp = maxHp;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    public void JoinCircle(Circle circle)
    {
        OwnerCircle = circle;
        CurrentHp = maxHp;
    }

    public void SetTargetSlot(Vector3 worldPos)
    {
        TargetSlotPosition = worldPos;
    }

    protected virtual void Update()
    {
        if (OwnerCircle == null) return;
        MoveToFormationSlot();
    }

    protected virtual void MoveToFormationSlot()
    {
        Vector3 toSlot = TargetSlotPosition - transform.position;
        if (toSlot.sqrMagnitude <= 0.0025f) return;

        // 진형 슬롯까지 부드럽게 추적
        transform.position = Vector3.MoveTowards(
            transform.position,
            TargetSlotPosition,
            moveSpeed * Time.deltaTime
        );

        if (spriteRenderer != null && Mathf.Abs(toSlot.x) > 0.02f)
        {
            spriteRenderer.flipX = toSlot.x < 0f;
        }
    }
}