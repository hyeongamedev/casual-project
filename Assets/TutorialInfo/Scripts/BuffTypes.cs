// BuffTypes.cs
using UnityEngine;
public class SkillCard
{
    public CardType cardType;    // 카드 타입: Buff 또는 Attack
    public StatType targetStat;
    public ModKind modKind;
    public float value;          // Add면 +2, Mult면 +0.2(=+20%)
    public int remainingTurns;  // 필요 없다면 제거 가능 (공격 카드는 0)
    public Sprite sp;
    public int cost;             // 카드 사용 코스트
    public Color cardColor;      // 카드 색상 (UI 강조색)
    public string skillName;      // 스킬 이름 (UI 표시용)

    public SkillCard(CardType type, StatType stat, ModKind kind, float value, int turns = 0, Sprite sp = null, int cost = 0, Color color = default, string skillName = "")
    {
        cardType = type;
        targetStat = stat;
        modKind = kind;
        this.value = value;
        remainingTurns = turns;
        this.sp = sp;
        this.cost = cost;
        // color가 default(Color)이면 흰색으로 설정
        this.cardColor = color == default(Color) ? Color.white : color;
        // skillName이 비어있으면 targetStat을 기본값으로 사용
        this.skillName = string.IsNullOrEmpty(skillName) ? stat.ToString() : skillName;
    }

    // 공격 카드 여부 확인
    public bool IsAttackCard()
    {
        return cardType == CardType.Attack;
    }
}