using UnityEngine;

public enum UnitParty
{
    Player,
    AI1,
    AI2,
    AI3
}

public enum UnitRole
{
    Vanguard, // 전위 (기사, 창병)
    Ranged    // 후위 (궁수)
}

public abstract class Unit : MonoBehaviour
{
    [Header("소속 & 스탯")]
    [SerializeField] private UnitParty initialParty = UnitParty.AI1;
    [SerializeField] protected float maxHp = 30f;
    [SerializeField] protected float moveSpeed = 7f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackRange = 1.2f;
    [SerializeField] protected float attackCooldown = 1f;

    [Header("비주얼 (세력별 색상 테스트용)")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected Color playerColor = Color.blue;
    [SerializeField] protected Color ai1Color = Color.red;
    [SerializeField] protected Color ai2Color = new Color(0.7f, 0.2f, 0.9f);
    [SerializeField] protected Color ai3Color = new Color(1f, 0.75f, 0.1f);

    public UnitParty Party { get; protected set; }
    public Circle OwnerCircle { get; protected set; }
    protected float CurrentHp;
    protected Vector3 TargetSlotPosition;

    public abstract UnitRole Role { get; }

    protected virtual void Awake()
    {
        Party = initialParty;
        CurrentHp = maxHp;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        ApplyPartyColor();
    }

    public bool IsHostileTo(Unit other)
    {
        return other != null && other.Party != Party;
    }

    public bool IsHostileTo(UnitParty otherParty)
    {
        return otherParty != Party;
    }

    public void JoinCircle(Circle circle, UnitParty newParty)
    {
        OwnerCircle = circle;
        Party = newParty;
        CurrentHp = maxHp;
        ApplyPartyColor();
    }

    public void SetTargetSlot(Vector3 worldPos)
    {
        TargetSlotPosition = worldPos;
    }

    protected void ApplyPartyColor()
    {
        if (spriteRenderer == null) return;

        spriteRenderer.color = Party switch
        {
            UnitParty.Player => playerColor,
            UnitParty.AI1 => ai1Color,
            UnitParty.AI2 => ai2Color,
            UnitParty.AI3 => ai3Color,
            _ => Color.white
        };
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

        transform.position = Vector3.MoveTowards(
            transform.position,
            TargetSlotPosition,
            moveSpeed * Time.deltaTime
        );
    }
}