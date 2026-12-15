using UnityEngine;

[System.Serializable]
public struct ArcherSprites
{
    public Sprite[] idle;   // Archer_Idle
    public Sprite[] move;   // Archer_Run
    public Sprite[] shoot;  // Archer_Shoot
}

public class Archer : Unit
{
    [Header("팀별 스프라이트")]
    [SerializeField] private ArcherSprites black;
    [SerializeField] private ArcherSprites blue;
    [SerializeField] private ArcherSprites purple;
    [SerializeField] private ArcherSprites red;
    [SerializeField] private ArcherSprites yellow;

    public override UnitRole Role => UnitRole.Ranged;

    protected override Sprite[] GetFrames(UnitAnimState state)
    {
        ArcherSprites s = GetSet(Party);

        switch (state)
        {
            case UnitAnimState.Move:
                return s.move;

            case UnitAnimState.Attack:
                return s.shoot;

            default:
                return s.idle;
        }
    }

    private ArcherSprites GetSet(UnitParty party)
    {
        ArcherSprites set = party switch
        {
            UnitParty.Black => black,
            UnitParty.Blue => blue,
            UnitParty.Purple => purple,
            UnitParty.Yellow => yellow,
            _ => red
        };

        // 해당 팀 Idle이 비어 있으면 Red로 대체 (팀 이미지가 다 채워지면 삭제 가능)
        return (set.idle != null && set.idle.Length > 0) ? set : red;
    }
}