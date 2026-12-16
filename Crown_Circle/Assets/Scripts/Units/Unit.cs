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

// 공격 방향 (왼쪽 계열은 flipX로 처리하므로 오른쪽 계열만 존재)
public enum AttackDir
{
    Right,
    DownRight,
    Down,
    UpRight,
    Up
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

    [Header("애니메이션 프레임 간격 (초/프레임)")]
    [SerializeField] private float idleFrameInterval = 0.25f;
    [SerializeField] private float moveFrameInterval = 0.12f;
    [SerializeField] private float attackFrameInterval = 0.08f;
    [SerializeField] private float attackVisualDuration = 0.2f;
    [SerializeField] private float moveStopDelay = 0.1f;
    private float _moveHoldTimer;

    [Header("비주얼")]
    [SerializeField] protected SpriteRenderer spriteRenderer;

    public UnitParty Party { get; protected set; }
    public Circle OwnerCircle { get; protected set; }
    public UnitAnimState AnimState { get; protected set; } = UnitAnimState.Idle;
    public abstract UnitRole Role { get; }

    // 자식이 GetFrames에서 공격 방향별 스프라이트를 고를 때 사용
    protected AttackDir CurrentAttackDir { get; private set; } = AttackDir.Right;

    protected float CurrentHp;
    protected Vector3 TargetSlotPosition;
    private float _attackVisualTimer;
    private float _frameTimer;
    private int _frameIndex;

    protected abstract Sprite[] GetFrames(UnitAnimState state);

    ////////////// - 라이프 사이클 - //////////////

    protected virtual void Awake()
    {
        Party = initialParty;
        CurrentHp = maxHp;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        ResetFrameAnimation();
        ApplyVisual();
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

        UpdateFrameAnimation();

        if (OwnerCircle == null) return;
        MoveToFormationSlot();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        idleFrameInterval = Mathf.Max(0.02f, idleFrameInterval);
        moveFrameInterval = Mathf.Max(0.02f, moveFrameInterval);
        attackFrameInterval = Mathf.Max(0.02f, attackFrameInterval);
        attackVisualDuration = Mathf.Max(0f, attackVisualDuration);

        Party = initialParty;
        _frameIndex = 0;
        ApplyVisual();
    }
#endif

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
        _attackVisualTimer = 0f;
        SetAnimState(UnitAnimState.Idle, forceRefresh: true);
    }

    public void SetTargetSlot(Vector3 worldPos)
    {
        TargetSlotPosition = worldPos;
    }


    ////////////// - 공격 연출 - //////////////

    // 기존 호출부 호환용: 좌우만 지정
    public void TriggerAttackVisual(float? facingX = null)
    {
        float x = facingX ?? (spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f);
        TriggerAttackVisual(new Vector2(x, 0f));
    }

    // 방향 벡터(공격자 → 대상)를 넘기면 알맞은 방향의 공격 모션을 재생
    public void TriggerAttackVisual(Vector2 direction)
    {
        if (spriteRenderer != null && Mathf.Abs(direction.x) > 0.02f)
        {
            spriteRenderer.flipX = direction.x < 0f;
        }

        CurrentAttackDir = DirectionToAttackDir(direction);
        OnAttackVisualStart();

        // 공격 프레임이 한 바퀴 다 도는 시간 이상으로 유지
        float duration = attackVisualDuration;
        float attackInterval = GetFrameInterval(UnitAnimState.Attack);
        Sprite[] frames = GetFrames(UnitAnimState.Attack);
        if (frames != null && frames.Length > 1)
        {
            duration = Mathf.Max(duration, frames.Length * attackInterval);
        }

        _attackVisualTimer = duration;
        SetAnimState(UnitAnimState.Attack, forceRefresh: true);
    }

    // 공격 모션이 시작될 때 호출 (공격 모션을 번갈아 쓰는 자식 등이 사용)
    protected virtual void OnAttackVisualStart() { }

    private static AttackDir DirectionToAttackDir(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.0001f) return AttackDir.Right;

        // 좌우는 flipX로 처리하므로 x는 절댓값으로 본다
        float angle = Mathf.Atan2(dir.y, Mathf.Abs(dir.x)) * Mathf.Rad2Deg; // -90 ~ 90

        if (angle > 67.5f) return AttackDir.Up;
        if (angle > 22.5f) return AttackDir.UpRight;
        if (angle > -22.5f) return AttackDir.Right;
        if (angle > -67.5f) return AttackDir.DownRight;
        return AttackDir.Down;
    }


    ////////////// - 프레임 애니메이션 - //////////////

    protected virtual float GetFrameInterval(UnitAnimState state)
    {
        float raw = state switch
        {
            UnitAnimState.Move => moveFrameInterval,
            UnitAnimState.Attack => attackFrameInterval,
            _ => idleFrameInterval
        };

        return Mathf.Max(0.02f, raw);
    }

    protected void SetAnimState(UnitAnimState nextState, bool forceRefresh = false)
    {
        if (!forceRefresh && AnimState == nextState) return;
        AnimState = nextState;
        ResetFrameAnimation();
        ApplyVisual();
    }

    private void ResetFrameAnimation()
    {
        _frameTimer = 0f;
        _frameIndex = 0;
    }

    private void UpdateFrameAnimation()
    {
        Sprite[] frames = GetFrames(AnimState);
        if (frames == null || frames.Length <= 1) return;

        float interval = GetFrameInterval(AnimState);
        _frameTimer += Time.deltaTime;

        if (_frameTimer >= interval)
        {
            _frameTimer -= interval;
            _frameIndex = (_frameIndex + 1) % frames.Length;
            ApplyVisual();
        }
    }

    protected virtual void ApplyVisual()
    {
        if (spriteRenderer == null) return;

        spriteRenderer.color = Color.white;

        spriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100f);

        Sprite targetSprite = ResolveCurrentSprite();
        if (targetSprite != null)
        {
            spriteRenderer.sprite = targetSprite;
        }
    }

    private Sprite ResolveCurrentSprite()
    {
        Sprite sprite = PickFrame(GetFrames(AnimState), _frameIndex);
        if (sprite != null) return sprite;

        // 현재 상태 배열이 비어 있으면 Idle 첫 프레임으로 폴백
        return PickFrame(GetFrames(UnitAnimState.Idle), 0);
    }

    private static Sprite PickFrame(Sprite[] frames, int index)
    {
        if (frames == null || frames.Length == 0) return null;

        int safeIndex = Mathf.Clamp(index, 0, frames.Length - 1);
        return frames[safeIndex];
    }

    // 자식에서 "배열이 비어 있으면 다른 배열 사용"을 쉽게 쓰기 위한 도우미
    protected static Sprite[] FirstNonEmpty(Sprite[] primary, Sprite[] fallback)
    {
        return (primary != null && primary.Length > 0) ? primary : fallback;
    }

    protected virtual void MoveToFormationSlot()
    {
        Vector3 toSlot = TargetSlotPosition - transform.position;
        float sqrDist = toSlot.sqrMagnitude;

        float threshold = (AnimState == UnitAnimState.Move) ? 0.0004f : 0.0025f;
        bool isMoving = sqrDist > threshold;

        // 움직이면 타이머 충전, 멈추면 감소
        if (isMoving) _moveHoldTimer = moveStopDelay;
        else _moveHoldTimer = Mathf.Max(0f, _moveHoldTimer - Time.deltaTime);

        if (_attackVisualTimer <= 0f)
        {
            bool showMove = isMoving || _moveHoldTimer > 0f;
            SetAnimState(showMove ? UnitAnimState.Move : UnitAnimState.Idle);
        }

        if (!isMoving)
        {
            transform.position = TargetSlotPosition;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            TargetSlotPosition,
            moveSpeed * Time.deltaTime
        );

        if (_attackVisualTimer <= 0f && spriteRenderer != null && Mathf.Abs(toSlot.x) > 0.02f)
        {
            spriteRenderer.flipX = toSlot.x < 0f;
        }
    }
}