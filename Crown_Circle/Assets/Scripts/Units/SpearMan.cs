using UnityEngine;

[System.Serializable]
public struct SpearmanSprites
{
    public Sprite[] idle;
    public Sprite[] move;
    public Sprite[] attackRight;
    public Sprite[] attackDownRight;
    public Sprite[] attackDown;
    public Sprite[] attackUpRight;
    public Sprite[] attackUp;
}

public class SpearMan : Unit
{
    public override UnitRole Role => UnitRole.Vanguard;

    [Header("팀별 스프라이트")]
    [SerializeField] private SpearmanSprites black;
    [SerializeField] private SpearmanSprites blue;
    [SerializeField] private SpearmanSprites purple;
    [SerializeField] private SpearmanSprites red;
    [SerializeField] private SpearmanSprites yellow;

    protected override Sprite[] GetFrames(UnitAnimState state)
    {
        SpearmanSprites s = GetSet(Party);

        switch (state)
        {
            case UnitAnimState.Move:
                return s.move;

            case UnitAnimState.Attack:
                Sprite[] dir = CurrentAttackDir switch
                {
                    AttackDir.DownRight => s.attackDownRight,
                    AttackDir.Down      => s.attackDown,
                    AttackDir.UpRight   => s.attackUpRight,
                    AttackDir.Up        => s.attackUp,
                    _                   => s.attackRight
                };
                return FirstNonEmpty(dir, s.attackRight);

            default:
                return s.idle;
        }
    }

    private SpearmanSprites GetSet(UnitParty party)
    {
        SpearmanSprites set = party switch
        {
            UnitParty.Black  => black,
            UnitParty.Blue   => blue,
            UnitParty.Purple => purple,
            UnitParty.Yellow => yellow,
            _ => red
        };

        // 해당 팀 Idle이 비어 있으면 Red로 대체 (팀 이미지가 다 채워지면 삭제 가능)
        return FirstNonEmpty(set.idle, null) != null ? set : red;
    }
}