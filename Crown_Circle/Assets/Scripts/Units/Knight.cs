using UnityEngine;

[System.Serializable]
public struct KnightSprites
{
    public Sprite[] idle;     // Warrior_Idle
    public Sprite[] move;     // Warrior_Run
    public Sprite[] attack1;  // Warrior_Attack1
    public Sprite[] attack2;  // Warrior_Attack2
}

public class Knight : Unit
{
    [Header("팀별 스프라이트")]
    [SerializeField] private KnightSprites black;
    [SerializeField] private KnightSprites blue;
    [SerializeField] private KnightSprites purple;
    [SerializeField] private KnightSprites red;
    [SerializeField] private KnightSprites yellow;

    private bool _useSecondAttack;

    public override UnitRole Role => UnitRole.Vanguard;

    // 공격할 때마다 Attack1 / Attack2를 번갈아 사용
    protected override void OnAttackVisualStart()
    {
        _useSecondAttack = !_useSecondAttack;
    }

    protected override Sprite[] GetFrames(UnitAnimState state)
    {
        KnightSprites s = GetSet(Party);

        switch (state)
        {
            case UnitAnimState.Move:
                return s.move;

            case UnitAnimState.Attack:
                Sprite[] chosen = _useSecondAttack ? s.attack2 : s.attack1;
                return FirstNonEmpty(chosen, s.attack1);

            default:
                return s.idle;
        }
    }

    private KnightSprites GetSet(UnitParty party)
    {
        KnightSprites set = party switch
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