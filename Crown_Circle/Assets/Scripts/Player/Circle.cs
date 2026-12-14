using System.Collections.Generic;
using UnityEditor.Searcher;
using UnityEngine;

public class Circle : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PlayerMove playerMove;

    [Header("원 크기 & 간격 설정")]
    [SerializeField] private float minRadius = 1.5f;         // 최소 원 반경
    [SerializeField] private float vanguardSpacing = 1.1f;   // 외곽 기사/창병 사이 간격
    [SerializeField] private float archerSpacing = 0.95f;    // 내부 궁수 사이 간격
    [SerializeField] private float innerMargin = 0.6f;       // 외곽선과 궁수 사이 여유 거리

    [Header("이속 감소 설정")]
    [SerializeField] private float speedPenaltyPerRadius = 0.08f; // 반경 1 증가당 이속 감소율
    [SerializeField] private float minSpeedMultiplier = 0.35f;    // 최소 이속 배율 하한

    private readonly List<Unit> _vanguards = new(); // 기사 + 창병
    private readonly List<Archer> _archers = new(); // 궁수

    public float CurrentRadius { get; private set; }
    public int VanguardCount => _vanguards.Count;
    public int ArcherCount => _archers.Count;

    private void Awake()
    {
        if (playerMove == null)
        {
            playerMove = GetComponent<PlayerMove>();
        }
        CurrentRadius = minRadius;
    }

    private void Update()
    {
        RecalculateRadiusAndSpeed();
        UpdateAllUnitPositions();
    }

    public void AddUnit(Unit unit)
    {
        if (unit == null) return;

        if (unit.Role == UnitRole.Vanguard)
        {
            if (_vanguards.Contains(unit)) return;
            _vanguards.Add(unit);
        }
        else if (unit is Archer archer)
        {
            if (_archers.Contains(archer)) return;
            _archers.Add(archer);
        }

        unit.JoinCircle(this);
        RecalculateRadiusAndSpeed();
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
        // 1. 기사·창병 숫자에 따른 외곽 둘레 기반 반경
        float vanguardCircumference = _vanguards.Count * vanguardSpacing;
        float radiusByVanguard = vanguardCircumference / (2f * Mathf.PI);

        // 2. 궁수 숫자 수용에 필요한 최소 내부 반경 (궁수 자리가 부족하면 원 확장)
        float radiusByArchers = CalculateRequiredRadiusForArchers(_archers.Count);

        // 둘 중 더 큰 값으로 최종 반경 결정
        CurrentRadius = Mathf.Max(minRadius, radiusByVanguard, radiusByArchers);

        // 3. 원이 커질수록 이동속도 감소 반영
        if (playerMove != null)
        {
            float extraRadius = Mathf.Max(0f, CurrentRadius - minRadius);
            float multiplier = Mathf.Clamp(1f - (extraRadius * speedPenaltyPerRadius), minSpeedMultiplier, 1f);
            playerMove.SetSpeedMultiplier(multiplier);
        }
    }

    private float CalculateRequiredRadiusForArchers(int archerCount)
    {
        if (archerCount <= 0) return 0f;

        // 중심부터 동심원 링(ring = 1, 2, 3...)으로 채울 때 필요한 최대 링 반경 계산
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

        // 1. 기사 & 창병: 원의 가장 바깥 둘레에 균등 배치
        int vCount = _vanguards.Count;
        for (int i = 0; i < vCount; i++)
        {
            if (_vanguards[i] == null) continue;
            float angle = (i * Mathf.PI * 2f) / vCount;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * CurrentRadius;
            _vanguards[i].SetTargetSlot(center + offset);
        }

        // 2. 궁수: 원 안쪽 중심부터 차례대로 동심원을 그리며 배치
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
                    // 링마다 각도를 살짝 비틀어(ring * 0.5f) 겹치지 않고 촘촘히 보이게 배치
                    float angle = (j * Mathf.PI * 2f) / countInThisRing + (ring * 0.5f);
                    Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * ringRadius;
                    archer.SetTargetSlot(center + offset);
                }
                index++;
            }
            ring++;
        }
    }

    // 씬 뷰에서 현재 원 반경과 궁수 내부 영역을 바로 눈으로 확인하기 위한 기즈모
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, CurrentRadius);

        Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, CurrentRadius - innerMargin));
    }
}