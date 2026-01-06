// // EnemyStatManager.cs
// using UnityEngine;
// using System;





// public class EnemyStatManager : MonoBehaviour
// {
//     [Header("Templates")]
//     [SerializeField] private EnemyStatData enemyStatData;

//     public float CurrentHP { get; private set; }
//     public int CurrentStage { get; private set; }

//     public event Action<float, float> OnHealthChanged; // (현재HP, 최대HP)
//     public event Action OnDied;

//     private void Awake()
// {
//     if (enemyStatData == null)
//         Debug.LogWarning("[EnemyStatManager] StatData가 비어있습니다.");

//     CurrentStage = 0;
//     CurrentHP = GetMaxHP(CurrentStage);
//     NotifyHPChanged();

// }


//     // ===== 스탯 조회 =====
//     public float GetMaxHP(int stage = -1)
//     {
//         if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
//             return 1f;
//         if (stage < 0) stage = CurrentStage;
//         stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
//         return enemyStatData.enemies[stage].maxHP;
//     }

//     public float GetAttack(int stage = -1)
//     {
//         if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
//             return 0f;
//         if (stage < 0) stage = CurrentStage;
//         stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
//         return enemyStatData.enemies[stage].attack;
//     }

//     public float GetDefense(int stage = -1)
//     {
//         if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
//             return 0f;
//         if (stage < 0) stage = CurrentStage;
//         stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
//         return enemyStatData.enemies[stage].defense;
//     }

//     // ===== 데미지/회복 =====
//     // amount는 "양수 데미지 양"으로 넘겨줘. applyDefense가 true면 방어를 뺀 뒤 최소 1을 보장해.
//     // HP 감소 부분(네 코드 그대로, 마지막 줄은 그대로 둬도 되고 Die()를 직접 호출해도 됨)
// public void HitMonster(float amount, bool applyDefense = false)
// {
//     float before = CurrentHP;

//     float def = applyDefense ? GetDefense(CurrentStage) : 0f;
//     float dmg = Mathf.Max(0f, amount - def);
//     if (applyDefense) dmg = Mathf.Max(1f, dmg);

//     CurrentHP = Mathf.Clamp(CurrentHP - dmg, 0f, GetMaxHP(CurrentStage));
//     NotifyHPChanged();

//     Debug.Log($"[Hit] raw:{amount}, def:{def}, final:{dmg}  HP {before} -> {CurrentHP}");

//     if (CurrentHP <= 0f) OnDied?.Invoke(); // 또는 Die();
// }





//     public void Heal(float amount)
//     {
//         float before = CurrentHP;
//         float add = Mathf.Max(0f, amount);
//         CurrentHP = Mathf.Clamp(CurrentHP + add, 0f, GetMaxHP(CurrentStage));
//         NotifyHPChanged();
//         Debug.Log($"[Heal] +{add}  HP {before} -> {CurrentHP}");
//     }

//     public void FullHeal()
//     {
//         CurrentHP = GetMaxHP(CurrentStage);
//         NotifyHPChanged();
//     }

//     private void NotifyHPChanged()
//     {
//         OnHealthChanged?.Invoke(CurrentHP, GetMaxHP(CurrentStage));
//     }
// }
// EnemyStatManager.cs
using UnityEngine;
using System;
using System.Collections;

public class EnemyStatManager : MonoBehaviour
{
    public static EnemyStatManager Instance;

    [Header("Templates")]
    [SerializeField] private EnemyStatData enemyStatData;

    public float CurrentHP { get; private set; }
    public int CurrentStage { get; private set; }

    public event Action<float, float> OnHealthChanged; // (현재HP, 최대HP)
    public event Action OnDied;
    public event Action<int> OnStageChanged;  // 스테이지 변경 시 호출 (새 스테이지 번호)
    public event Action OnAllEnemiesDefeated;  // 모든 몬스터 처치 시 호출

    [Header("Death")]
    [SerializeField] private float destroyDelay = 0.5f;   // 사망 후 파괴 딜레이
    [SerializeField] private GameObject deathEffect;      // 사망 이펙트(옵션)
    [SerializeField] private Animator animator;           // 사망 트리거(옵션)
    private bool isDead = false;

    private void Awake()
    {
        // 싱글톤 패턴 (씬별로 하나만 존재)
        // 주의: EnemyStatManager는 DontDestroyOnLoad를 사용하지 않음 (씬별로 다른 몬스터가 있을 수 있음)
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("[EnemyStatManager] EnemyStatManager 인스턴스 초기화 완료");
        }
        else
        {
            Debug.LogWarning($"[EnemyStatManager] 중복 인스턴스 감지. 기존 인스턴스 유지. (새 인스턴스: {gameObject.name})");
            Destroy(gameObject);
            return;
        }

        if (enemyStatData == null)
        {
            Debug.LogWarning("[EnemyStatManager] StatData가 비어있습니다.");
        }

        // 초기화 (enemyStatData가 null이어도 기본값으로 초기화)
        CurrentStage = 0;                          // 0부터 시작
        CurrentHP = GetMaxHP(CurrentStage);        // 시작 HP
        NotifyHPChanged();

        // 사망 이벤트 연결
        OnDied += Die;
        
        Debug.Log($"[EnemyStatManager] 초기화 완료. HP: {CurrentHP}/{GetMaxHP(CurrentStage)}, Stage: {CurrentStage}");
    }

    // ===== 스탯 조회 =====
    public float GetMaxHP(int stage = -1)
    {
        if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
            return 1f;
        if (stage < 0) stage = CurrentStage;
        stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
        return enemyStatData.enemies[stage].maxHP;
    }

    public float GetAttack(int stage = -1)
    {
        if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
            return 0f;
        if (stage < 0) stage = CurrentStage;
        stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
        return enemyStatData.enemies[stage].attack;
    }

    public float GetDefense(int stage = -1)
    {
        if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
            return 0f;
        if (stage < 0) stage = CurrentStage;
        stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
        return enemyStatData.enemies[stage].defense;
    }

    /// <summary>
    /// 몬스터 이름 가져오기
    /// </summary>
    public string GetEnemyName(int stage = -1)
    {
        if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
            return "Unknown";
        if (stage < 0) stage = CurrentStage;
        stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
        return enemyStatData.enemies[stage].name;
    }

    /// <summary>
    /// 현재 몬스터 이름 가져오기
    /// </summary>
    public string GetCurrentEnemyName()
    {
        return GetEnemyName(CurrentStage);
    }

    /// <summary>
    /// 몬스터 스프라이트 가져오기
    /// </summary>
    public Sprite GetEnemySprite(int stage = -1)
    {
        if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
            return null;
        if (stage < 0) stage = CurrentStage;
        stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
        return enemyStatData.enemies[stage].sprite;
    }

    /// <summary>
    /// 현재 몬스터 스프라이트 가져오기
    /// </summary>
    public Sprite GetCurrentEnemySprite()
    {
        return GetEnemySprite(CurrentStage);
    }

    /// <summary>
    /// 몬스터 설명 가져오기
    /// </summary>
    public string GetEnemyDescription(int stage = -1)
    {
        if (enemyStatData == null || enemyStatData.enemies == null || enemyStatData.enemies.Length == 0)
            return "";
        if (stage < 0) stage = CurrentStage;
        stage = Mathf.Clamp(stage, 0, enemyStatData.enemies.Length - 1);
        return enemyStatData.enemies[stage].description;
    }

    /// <summary>
    /// 현재 몬스터 설명 가져오기
    /// </summary>
    public string GetCurrentEnemyDescription()
    {
        return GetEnemyDescription(CurrentStage);
    }

    // ===== 데미지/회복 =====
    // amount는 "양수 데미지 양". applyDefense가 true면 방어를 빼고 최소 1 보장.
    public void HitMonster(float amount, bool applyDefense = false)
    {
        float before = CurrentHP;

        float def = applyDefense ? GetDefense(CurrentStage) : 0f;
        float dmg = Mathf.Max(0f, amount - def);
        if (applyDefense) dmg = Mathf.Max(1f, dmg);

        // 플레이어 공격 애니메이션 재생
        if (CombatAnimationManager.Instance != null)
        {
            CombatAnimationManager.Instance.PlayPlayerAttackAnimation();
        }

        // 데미지 텍스트 표시
        if (DamageTextManager.Instance != null)
        {
            DamageTextManager.Instance.ShowEnemyDamage(dmg);
        }

        CurrentHP = Mathf.Clamp(CurrentHP - dmg, 0f, GetMaxHP(CurrentStage));
        NotifyHPChanged();

        Debug.Log($"[Hit] raw:{amount}, def:{def}, final:{dmg}  HP {before} -> {CurrentHP}");

        if (CurrentHP <= 0f)
            OnDied?.Invoke();
    }

    public void Heal(float amount)
    {
        float before = CurrentHP;
        float add = Mathf.Max(0f, amount);
        CurrentHP = Mathf.Clamp(CurrentHP + add, 0f, GetMaxHP(CurrentStage));
        NotifyHPChanged();
        Debug.Log($"[Heal] +{add}  HP {before} -> {CurrentHP}");
    }

    public void FullHeal()
    {
        CurrentHP = GetMaxHP(CurrentStage);
        NotifyHPChanged();
    }

    private void NotifyHPChanged()
    {
        OnHealthChanged?.Invoke(CurrentHP, GetMaxHP(CurrentStage));
    }

    // ===== 사망 처리 =====
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // 다음 스테이지가 있는지 확인
        if (HasNextStage())
        {
            // 다음 스테이지로 진행
            StartCoroutine(TransitionToNextStage());
        }
        else
        {
            // 모든 몬스터 처치 완료
            OnAllEnemiesDefeated?.Invoke();
            
            // 몬스터 파괴 처리
            foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
            foreach (var c in GetComponentsInChildren<Collider>())   c.enabled = false;
            if (TryGetComponent<Rigidbody2D>(out var rb2d)) rb2d.simulated = false;
            if (TryGetComponent<Rigidbody>(out var rb))     rb.isKinematic = true;

            if (animator) animator.SetTrigger("Die");
            if (deathEffect) Instantiate(deathEffect, transform.position, Quaternion.identity);

            StartCoroutine(DestroyAfterDelay());
        }
    }

    /// <summary>
    /// 다음 스테이지가 있는지 확인
    /// </summary>
    private bool HasNextStage()
    {
        if (enemyStatData == null || enemyStatData.enemies == null)
            return false;
        
        return CurrentStage + 1 < enemyStatData.enemies.Length;
    }

    /// <summary>
    /// 다음 스테이지로 전환하는 코루틴
    /// </summary>
    private IEnumerator TransitionToNextStage()
    {
        // 사망 애니메이션 및 이펙트
        if (animator) animator.SetTrigger("Die");
        if (deathEffect) Instantiate(deathEffect, transform.position, Quaternion.identity);

        // 딜레이 대기
        if (destroyDelay > 0f)
            yield return new WaitForSeconds(destroyDelay);

        // 다음 스테이지로 전환
        CurrentStage++;
        isDead = false;  // 사망 상태 해제

        // HP를 다음 스테이지의 최대 HP로 회복
        CurrentHP = GetMaxHP(CurrentStage);

        // Collider 등 다시 활성화
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = true;
        foreach (var c in GetComponentsInChildren<Collider>())   c.enabled = true;
        if (TryGetComponent<Rigidbody2D>(out var rb2d)) rb2d.simulated = true;
        if (TryGetComponent<Rigidbody>(out var rb))     rb.isKinematic = false;

        // 스테이지 변경 이벤트 발생
        OnStageChanged?.Invoke(CurrentStage);
        
        // HP 변경 알림
        NotifyHPChanged();

        Debug.Log($"[EnemyStatManager] 다음 스테이지로 전환: Stage {CurrentStage} - {GetEnemyName(CurrentStage)} (HP: {CurrentHP}/{GetMaxHP(CurrentStage)})");
    }

    private IEnumerator DestroyAfterDelay()
    {
        if (destroyDelay > 0f)
            yield return new WaitForSeconds(destroyDelay);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        OnDied -= Die;
        
        // 씬 전환 시 Instance를 null로 설정 (씬별로 다른 몬스터가 있을 수 있음)
        if (Instance == this)
        {
            Instance = null;
            Debug.Log("[EnemyStatManager] EnemyStatManager 인스턴스 해제");
        }
    }
}
