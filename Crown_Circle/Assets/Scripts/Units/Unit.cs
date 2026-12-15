using UnityEngine;

public enum UnitParty
{
    Black,
    Blue,
    Purple,
    Red,
    Yellow
}

public enum UnitRole
{
    Vanguard, // 전위 (기사, 창병)
    Ranged    // 후위 (궁수)
}

public enum UnitAnimState
{
    Idle,
    Move,
    Attack
}

[System.Serializable]
public struct PartySpriteSet
{
    public Sprite idleSprite;
    public Sprite moveSprite;
    public Sprite attackSprite;
}

public abstract class Unit : MonoBehaviour
{
    [Header("소속 & 스탯")]
    [SerializeField] private UnitParty initialParty = UnitParty.Red;
    [SerializeField] protected float maxHp = 30f;
    [SerializeField] protected float moveSpeed = 7f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackRange = 1.2f;
    [SerializeField] protected float attackCooldown = 1f;

    [Header("공격 모션 유지 시간")]
    [SerializeField] private float attackVisualDuration = 0.2f;

    [Header("비주얼 (5팀 × 대기/이동/공격 스프라이트)")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] private PartySpriteSet blackSprites;
    [SerializeField] private PartySpriteSet blueSprites;
    [SerializeField] private PartySpriteSet purpleSprites;
    [SerializeField] private PartySpriteSet redSprites;
    [SerializeField] private PartySpriteSet yellowSprites;

    public UnitParty Party { get; protected set; }
    public Circle OwnerCircle { get; protected set; }
    public UnitAnimState AnimState { get; protected set; } = UnitAnimState.Idle;

    protected float CurrentHp;
    protected Vector3 TargetSlotPosition;

    private float _attackVisualTimer;

    public abstract UnitRole Role { get; }

    protected virtual void Awake()
    {
        Party = initialParty;
        CurrentHp = maxHp;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        ApplyVisual();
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
        AnimState = UnitAnimState.Idle;
        _attackVisualTimer = 0f;
        ApplyVisual();
    }

    public void SetTargetSlot(Vector3 worldPos)
    {
        TargetSlotPosition = worldPos;
    }

    // 자식 클래스(기사/창병/궁수)에서 공격을 발동할 때 호출
    public void TriggerAttackVisual(float? facingX = null)
    {
        if (facingX.HasValue && spriteRenderer != null && Mathf.Abs(facingX.Value) > 0.02f)
        {
            spriteRenderer.flipX = facingX.Value < 0f;
        }

        _attackVisualTimer = attackVisualDuration;
        SetAnimState(UnitAnimState.Attack);
    }

    protected void SetAnimState(UnitAnimState nextState)
    {
        if (AnimState == nextState) return;
        AnimState = nextState;
        ApplyVisual();
    }

    protected virtual void ApplyVisual()
    {
        if (spriteRenderer == null) return;

        spriteRenderer.color = Color.white;

        PartySpriteSet set = GetPartySpriteSet(Party);
        Sprite targetSprite = AnimState switch
        {
            UnitAnimState.Move => set.moveSprite != null ? set.moveSprite : set.idleSprite,
            UnitAnimState.Attack => set.attackSprite != null ? set.attackSprite : set.idleSprite,
            _ => set.idleSprite
        };

        if (targetSprite != null)
        {
            spriteRenderer.sprite = targetSprite;
        }
    }

    protected virtual PartySpriteSet GetPartySpriteSet(UnitParty party)
    {
        return party switch
        {
            UnitParty.Black => blackSprites,
            UnitParty.Blue => blueSprites,
            UnitParty.Purple => purpleSprites,
            UnitParty.Red => redSprites,
            UnitParty.Yellow => yellowSprites,
            _ => default
        };
    }

    protected virtual void Update()
    {
        if (_attackVisualTimer > 0f)
        {
            _attackVisualTimer -= Time.deltaTime;
            if (_attackVisualTimer <= 0f)
            {
                _attackVisualTimer = 0f;
                SetAnimState(UnitAnimState.Idle);
            }
        }

        if (OwnerCircle == null) return;
        MoveToFormationSlot();
    }

    protected virtual void MoveToFormationSlot()
    {
        Vector3 toSlot = TargetSlotPosition - transform.position;
        bool isMoving = toSlot.sqrMagnitude > 0.0025f;

        if (_attackVisualTimer <= 0f)
        {
            SetAnimState(isMoving ? UnitAnimState.Move : UnitAnimState.Idle);
        }

        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            TargetSlotPosition,
            moveSpeed * Time.deltaTime
        );

        if (spriteRenderer != null && Mathf.Abs(toSlot.x) > 0.02f)
        {
            spriteRenderer.flipX = toSlot.x < 0f;
        }

        if (_attackVisualTimer <= 0f && spriteRenderer != null && Mathf.Abs(toSlot.x) > 0.02f)
        {
            spriteRenderer.flipX = toSlot.x < 0f;
        }
    }
}