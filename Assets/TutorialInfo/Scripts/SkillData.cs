using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StatType { Attack, Defense, Speed, HP }
public enum ModKind { Add, Mult }  // Add: 고정 수치, Mult: 비율
public enum CardType { Buff, Attack }  // 카드 타입: 버프(지속 효과) 또는 공격(즉시 데미지)

[CreateAssetMenu(fileName = "New Skill", menuName = "Game/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("기본 정보")]
    public int id;                // 스킬 고유 ID
    public string skillName;       // 스킬 이름 (UI 표시용)
    public string description;    // 설명 (툴팁 등)

    [Header("카드 타입")]
    public CardType cardType = CardType.Buff;  // 버프(지속 효과) 또는 공격(즉시 데미지)

    [Header("효과 대상")]
    public StatType targetStat;   // 어떤 스탯에 적용되는지
    public ModKind modKind;       // 고정 추가인지, 배율 곱연산인지

    [Header("효과 범위")]
    public int minDuration;       // 지속턴 최소값
    public int maxDuration;       // 지속턴 최대값
    public int minEffect;         // 효과 최소값
    public int maxEffect;         // 효과 최대값

    [Header("코스트")]
    public int minCost = 1;       // 코스트 최소값
    public int maxCost = 3;       // 코스트 최대값

    [Header("연출")]
    public Sprite icon;           // 아이콘 이미지
    public Color buffColor;       // UI 강조색 (선택사항)

    // 실제 적용할 때 랜덤 굴려서 SkillCard 반환
    public SkillCard CreateInstance()
    {
        int duration = Random.Range(minDuration, maxDuration + 1);
        int effectValue = Random.Range(minEffect, maxEffect + 1);
        int cost = Random.Range(minCost, maxCost + 1);
        
        // 공격 카드면 지속 턴을 0으로 설정
        if (cardType == CardType.Attack)
        {
            duration = 0;
        }

        // Mult 버프의 경우: effectValue가 100보다 크면 퍼센트 값으로 간주하여 0.01~2.0 범위로 변환
        // 예: 50 = 0.5 (50%), 100 = 1.0 (100%), 150 = 1.5 (150%)
        float finalValue = effectValue;
        if (modKind == ModKind.Mult && effectValue > 1)
        {
            // 100보다 크면 퍼센트 값으로 간주 (50 = 0.5, 150 = 1.5)
            finalValue = effectValue / 100f;
        }

        // 스킬 이름 동적 생성 (효과와 정도 포함)
        // 이름 생성 시에는 원본 effectValue 사용 (퍼센트 표시용)
        string generatedName = GenerateSkillName(cardType, targetStat, modKind, effectValue, duration);
        
        // skillName이 비어있지 않으면 사용, 비어있으면 동적 생성된 이름 사용
        string finalName = !string.IsNullOrEmpty(skillName) ? skillName : generatedName;

        return new SkillCard(cardType, targetStat, modKind, finalValue, duration, icon, cost, buffColor, finalName);
    }

    /// <summary>
    /// 스킬 이름을 효과와 정도를 포함하여 동적으로 생성
    /// </summary>
    private string GenerateSkillName(CardType type, StatType stat, ModKind kind, float value, int duration)
    {
        string statName = stat.ToString();
        string valueStr;
        
        if (kind == ModKind.Add)
        {
            // Add: 고정 수치 - + 표기 포함
            valueStr = $"+{(int)value}";
        }
        else
        {
            // Mult: 비율
            // value가 100보다 크면 퍼센트 값으로 간주 (50 = 50%, 150 = 150%)
            // value가 1 이하면 배율로 간주 (0.5 = 50%, 1.5 = 150%)
            float percentValue;
            if (value > 100f)
            {
                // 100보다 크면 퍼센트 값으로 간주
                percentValue = value;
            }
            else if (value <= 1f)
            {
                // 1 이하면 배율로 간주하여 퍼센트로 변환
                percentValue = value * 100f;
            }
            else
            {
                // 1~100 사이면 이미 퍼센트 값
                percentValue = value;
            }
            
            valueStr = $"+{(int)percentValue}%";
        }

        if (type == CardType.Attack)
        {
            // 공격 카드: "Attack +30" 형식
            return $"Attack {valueStr}";
        }
        else
        {
            // 버프 카드: "Attack +50%" 또는 "Defense +15" 형식
            return $"{statName} {valueStr}";
        }
    }
}
