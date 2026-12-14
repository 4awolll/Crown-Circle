using System.Collections.Generic;
using UnityEngine;

public class Circle : MonoBehaviour
{
    [Header("진영 & 참조")]
    [SerializeField] private UnitParty party = UnitParty.Player;
    [SerializeField] private PlayerMove playerMove;

    [Header("원 크기 & 간격 설정")]
    [SerializeField] private float minRadius = 1.5f;
    [SerializeField] private float vanguardSpacing = 1.1f;
    [SerializeField] private float archerSpacing = 0.95f;
    [SerializeField] private float innerMargin = 0.6f;

    [Header("이속 감소 설정")]
    [SerializeField] private float speedPenaltyPerRadius = 0.08f;
    [SerializeField] private float minSpeedMultiplier = 0.35f;

    private readonly List<Unit> _vanguards = new();
    private readonly List<Archer> _archers = new();

    public UnitParty Party => party;
    public float CurrentRadius { get; private set; }
    public float CurrentSpeedMultiplier { get; private set; } = 1f;
    public int VanguardCount => _vanguards.Count;
    public int ArcherCount => _archers.Count;

    private void Awake()
    {
        if (playerMove == null)
        {
            playerMove = GetComponent<PlayerMove>();
        }
        CurrentRadius = minRadius;
        RecalculateRadiusAndSpeed();
    }

    private void Update()
    {
        RecalculateRadiusAndSpeed();
        UpdateAllUnitPositions();
    }

    public void AbsorbUnit(Unit unit)
    {
        if (unit == null) return;

        // 이미 다른 Circle에 속해 있다면 먼저 제거
        if (unit.OwnerCircle != null && unit.OwnerCircle != this)
        {
            unit.OwnerCircle.RemoveUnit(unit);
        }

        if (unit.Role == UnitRole.Vanguard)
        {
            if (!_vanguards.Contains(unit))
                _vanguards.Add(unit);
        }
        else if (unit is Archer archer)
        {
            if (!_archers.Contains(archer))
                _archers.Add(archer);
        }

        unit.JoinCircle(this, party);
        RecalculateRadiusAndSpeed();
        UpdateAllUnitPositions();
    }

    public void RemoveUnit(Unit unit)
    {
        if (unit == null) return;

        if (unit.Role == UnitRole.Vanguard)
            _vanguards.Remove(unit);
        else if (unit is Archer archer)
            _archers.Remove(archer);

        RecalculateRadiusAndSpeed();
    }

    private void RecalculateRadiusAndSpeed()
    {
        float vanguardCircumference = _vanguards.Count * vanguardSpacing;
        float radiusByVanguard = vanguardCircumference / (2f * Mathf.PI);
        float radiusByArchers = CalculateRequiredRadiusForArchers(_archers.Count);

        CurrentRadius = Mathf.Max(minRadius, radiusByVanguard, radiusByArchers);

        float extraRadius = Mathf.Max(0f, CurrentRadius - minRadius);
        CurrentSpeedMultiplier = Mathf.Clamp(1f - (extraRadius * speedPenaltyPerRadius), minSpeedMultiplier, 1f);

        if (playerMove != null)
        {
            playerMove.SetSpeedMultiplier(CurrentSpeedMultiplier);
        }
    }

    private float CalculateRequiredRadiusForArchers(int archerCount)
    {
        if (archerCount <= 0) return 0f;

        int placed = 0;
        int ring = 1;
        float lastRingRadius = 0f;

        while (placed < archerCount)
        {
            lastRingRadius = ring * archerSpacing;
            float ringCircumference = 2f * Mathf.PI * lastRingRadius;
            int capacityInRing = Mathf.Max(1, Mathf.FloorToInt(ringCircumference / archerSpacing));

            placed += capacityInRing;
            ring++;
        }

        return lastRingRadius + innerMargin;
    }

    private void UpdateAllUnitPositions()
    {
        Vector3 center = transform.position;

        int vCount = _vanguards.Count;
        for (int i = 0; i < vCount; i++)
        {
            if (_vanguards[i] == null) continue;
            float angle = (i * Mathf.PI * 2f) / vCount;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * CurrentRadius;
            _vanguards[i].SetTargetSlot(center + offset);
        }

        int aCount = _archers.Count;
        int index = 0;
        int ring = 1;

        while (index < aCount)
        {
            float ringRadius = ring * archerSpacing;
            float ringCircumference = 2f * Mathf.PI * ringRadius;
            int capacityInRing = Mathf.Max(1, Mathf.FloorToInt(ringCircumference / archerSpacing));
            int countInThisRing = Mathf.Min(capacityInRing, aCount - index);

            for (int j = 0; j < countInThisRing; j++)
            {
                Archer archer = _archers[index];
                if (archer != null)
                {
                    float angle = (j * Mathf.PI * 2f) / countInThisRing + (ring * 0.5f);
                    Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * ringRadius;
                    archer.SetTargetSlot(center + offset);
                }
                index++;
            }
            ring++;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, CurrentRadius);

        Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, CurrentRadius - innerMargin));
    }
}