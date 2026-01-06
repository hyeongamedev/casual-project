// PlayerStatManager.cs
using UnityEngine;
using System;


public class PlayerStatManager : MonoBehaviour
{
    public static PlayerStatManager Instance;

    [Header("Templates")]
    [SerializeField] private PlayerStatData statData;     // SO에서 기본값을 가져옴

    [Header("Runtime / Buffs")]
    [SerializeField] private BuffManager buffs = new BuffManager();
    public BuffManager Buffs => buffs; // 읽기 전용 접근자

    // 현재 HP는 런타임 상태로 별도 보관
    public float CurrentHP { get; private set; }

    // 이벤트(옵션): 체력 변동 알림이 필요하면 사용
    public event Action<float, float> OnHealthChanged; // (현재HP, 최대HP)
    public event Action OnDied;

    // ---- 초기화 ----
    private void Awake()
    {
        // 중복 인스턴스 체크를 먼저 수행
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[PlayerStatManager] 중복 인스턴스 감지. 기존 인스턴스 유지. (새 인스턴스: {gameObject.name}, 기존 인스턴스: {Instance.gameObject.name})");
            // 컴포넌트만 비활성화하고 파괴 (같은 GameObject에 다른 싱글톤이 있을 수 있음)
            enabled = false;
            Destroy(this);
            return;
        }

        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"[PlayerStatManager] PlayerStatManager 인스턴스 초기화 완료 (GameObject: {gameObject.name})");
        }

        if (statData == null)
        {
            Debug.LogWarning("[PlayerStatManager] StatData가 비어있습니다.");
        }
        
        // 시작 시 현재 HP = 최대 HP
        CurrentHP = GetMaxHP();
        NotifyHPChanged();
        
        Debug.Log($"[PlayerStatManager] 초기화 완료. HP: {CurrentHP}/{GetMaxHP()}");
    }

    // ---- 공개 API: 현재 최종 스탯 조회 ----
    public float GetMaxHP()
    {
        float baseVal = statData != null ? statData.baseMaxHP : 100f;
        float maxHP = Buffs.GetModifiedStat(StatType.HP, baseVal);
        
        // MaxHP가 증가했을 때 CurrentHP가 MaxHP를 초과하지 않도록 조정
        if (CurrentHP > maxHP)
        {
            CurrentHP = maxHP;
        }
        
        return maxHP;
    }

    public float GetAttack()
    {
        float baseVal = statData != null ? statData.baseAttack : 10f;
        return Buffs.GetModifiedStat(StatType.Attack, baseVal);
    }

    public float GetDefense()
    {
        float baseVal = statData != null ? statData.baseDefense : 5f;
        return Buffs.GetModifiedStat(StatType.Defense, baseVal);
    }

    // ---- 체력 증감 (데미지/회복 공통) ----
    /// <summary>
    /// delta가 +이면 '데미지', -이면 '회복'으로 처리.
    /// 내부에서 CurrentHP = Clamp(CurrentHP - delta, 0, MaxHP)
    /// </summary>
    public void ApplyHealthDelta(float delta, bool applyDefense = false)
    {
        float finalDelta = delta;

        // 방어력 적용 옵션(원하면 사용)
        if (applyDefense && delta > 0f)
        {
            float def = GetDefense();
            // 간단 예시: 실제데미지 = max(1, delta - def)
            finalDelta = Mathf.Max(1f, delta - def);
        }

        // 체력 갱신
        float maxHP = GetMaxHP();
        CurrentHP = Mathf.Clamp(CurrentHP - finalDelta, 0f, maxHP);//최소 최대값 고정
        
        // UI 업데이트 (이벤트 발생)
        NotifyHPChanged();

        // 사망 체크
        if (CurrentHP <= 0f) OnDied?.Invoke();
    }

    // ---- 유틸 ----
    public void FullHeal()
    {
        CurrentHP = GetMaxHP();
        NotifyHPChanged();
    }

    private void NotifyHPChanged()
    {
        OnHealthChanged?.Invoke(CurrentHP, GetMaxHP());
    }

    /// <summary>
    /// 현재 HP 값을 문자열로 반환 (디버그용)
    /// </summary>
    public string GetHPString()
    {
        float maxHP = GetMaxHP();
        float hpPercent = maxHP > 0 ? (CurrentHP / maxHP) * 100f : 0f;
        return $"HP: {CurrentHP:F1}/{maxHP:F1} ({hpPercent:F1}%)";
    }

#if UNITY_EDITOR
    // 디버그용 버튼이 필요하면 Odin/EditorGUILayout 등으로 확장 가능
    [ContextMenu("Debug: Take 10 Damage")]
    private void DebugTake10() => ApplyHealthDelta(10f, applyDefense: true);

    [ContextMenu("Debug: Heal 10")]
    private void DebugHeal10() => ApplyHealthDelta(-10f);
#endif

    void OnDestroy()
    {
        // 씬 전환 시 Instance를 null로 설정
        if (Instance == this)
        {
            Instance = null;
            Debug.Log("[PlayerStatManager] PlayerStatManager 인스턴스 해제");
        }
    }
}