using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FormationDebugTester : MonoBehaviour
{
    [Header("대상 Circle & 프리팹")]
    [SerializeField] private Circle playerCircle;
    [SerializeField] private Knight knightPrefab;
    [SerializeField] private Spearman spearmanPrefab;
    [SerializeField] private Archer archerPrefab;

    [Header("스폰 위치 오프셋")]
    [SerializeField] private float spawnDistanceFromLeader = 4f;

    private readonly List<Unit> _spawnedFieldUnits = new();
    private readonly List<Unit> _absorbedOrder = new();

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || playerCircle == null) return;

        // 1: AI1 기사 스폰
        if (kb.digit1Key.wasPressedThisFrame)
        {
            SpawnFieldUnit(knightPrefab, UnitParty.Black);
        }

        // 2: AI2 창병 스폰
        if (kb.digit2Key.wasPressedThisFrame)
        {
            SpawnFieldUnit(spearmanPrefab, UnitParty.Blue);
        }

        // 3: AI3 궁수 스폰
        if (kb.digit3Key.wasPressedThisFrame)
        {
            SpawnFieldUnit(archerPrefab, UnitParty.Purple);
        }

        // 4: 가장 가까운 필드 유닛(없으면 AI1 기사 생성 후)을 내 Circle에 즉시 흡수 (전위 외곽 확장)
        if (kb.digit4Key.wasPressedThisFrame)
        {
            Unit target = PopClosestFieldUnit();
            if (target == null && knightPrefab != null)
            {
                target = Instantiate(knightPrefab, GetRandomSpawnPosition(), Quaternion.identity);
            }
            AbsorbToPlayer(target);
        }

        // 5: 궁수를 내 Circle에 즉시 흡수 (내부 중심 채움 -> 부족 시 원 확장)
        if (kb.digit5Key.wasPressedThisFrame)
        {
            Archer archer = Instantiate(archerPrefab, GetRandomSpawnPosition(), Quaternion.identity);
            AbsorbToPlayer(archer);
        }

        // 0: 흡수했던 마지막 유닛 제거 (원 축소 및 이속 변화 확인)
        if (kb.digit0Key.wasPressedThisFrame)
        {
            RemoveLastAbsorbedUnit();
        }
    }

    private void SpawnFieldUnit(Unit prefab, UnitParty party)
    {
        if (prefab == null) return;

        Unit unit = Instantiate(prefab, GetRandomSpawnPosition(), Quaternion.identity);
        unit.JoinCircle(null, party); // 아직 어떤 Circle에도 흡수되지 않은 필드 유닛
        _spawnedFieldUnits.Add(unit);

        Debug.Log($"[Spawn] {party} {unit.GetType().Name} at {unit.transform.position}");
    }

    private void AbsorbToPlayer(Unit unit)
    {
        if (unit == null) return;

        playerCircle.AbsorbUnit(unit);
        _spawnedFieldUnits.Remove(unit);
        _absorbedOrder.Add(unit);

        LogFormationState("Absorb");
    }

    private void RemoveLastAbsorbedUnit()
    {
        while (_absorbedOrder.Count > 0)
        {
            Unit last = _absorbedOrder[_absorbedOrder.Count - 1];
            _absorbedOrder.RemoveAt(_absorbedOrder.Count - 1);

            if (last != null)
            {
                playerCircle.RemoveUnit(last);
                Destroy(last.gameObject);
                LogFormationState("Remove");
                return;
            }
        }
    }

    private Unit PopClosestFieldUnit()
    {
        Unit closest = null;
        float bestDistSq = float.MaxValue;
        Vector3 origin = playerCircle.transform.position;

        for (int i = _spawnedFieldUnits.Count - 1; i >= 0; i--)
        {
            Unit u = _spawnedFieldUnits[i];
            if (u == null)
            {
                _spawnedFieldUnits.RemoveAt(i);
                continue;
            }

            float distSq = (u.transform.position - origin).sqrMagnitude;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                closest = u;
            }
        }

        if (closest != null)
        {
            _spawnedFieldUnits.Remove(closest);
        }
        return closest;
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector2 dir = Random.insideUnitCircle.normalized;
        if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
        return playerCircle.transform.position + (Vector3)(dir * spawnDistanceFromLeader);
    }

    private void LogFormationState(string action)
    {
        Debug.Log(
            $"[{action}] 전위(기사/창병): {playerCircle.VanguardCount} | " +
            $"궁수: {playerCircle.ArcherCount} | " +
            $"반경: {playerCircle.CurrentRadius:F2} | " +
            $"이속배율: {playerCircle.CurrentSpeedMultiplier:F2}"
        );
    }
}