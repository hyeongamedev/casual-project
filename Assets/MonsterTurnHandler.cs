using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// 몬스터 턴 처리: 몬스터가 플레이어를 공격하는 로직을 담당합니다.
/// GameStateMachine의 MonsterTurn 상태에서 호출됩니다.
/// </summary>
public class MonsterTurnHandler : MonoBehaviour
{
    [Header("몬스터 공격 설정")]
    [SerializeField] private float attackDelay = 1f;  // 몬스터 공격 전 딜레이 (초)

    // 이벤트
    public event Action OnMonsterTurnCompleted;  // 몬스터 턴 완료 시 호출

    /// <summary>
    /// 몬스터 턴 시작: 딜레이 후 플레이어를 공격
    /// </summary>
    public void StartMonsterTurn()
    {
        StartCoroutine(MonsterAttackCoroutine());
    }

    /// <summary>
    /// 몬스터 공격 코루틴: 딜레이 후 플레이어를 공격
    /// </summary>
    private IEnumerator MonsterAttackCoroutine()
    {
        yield return new WaitForSeconds(attackDelay);
        MonsterAttack();
    }

    /// <summary>
    /// 몬스터가 플레이어를 공격
    /// </summary>
    private void MonsterAttack()
    {
        if (EnemyStatManager.Instance == null)
        {
            Debug.LogWarning("[MonsterTurnHandler] EnemyStatManager 인스턴스를 찾을 수 없습니다. 몬스터 공격을 건너뜁니다.");
            OnMonsterTurnCompleted?.Invoke();
            return;
        }

        if (PlayerStatManager.Instance == null)
        {
            Debug.LogWarning("[MonsterTurnHandler] PlayerStatManager 인스턴스를 찾을 수 없습니다. 몬스터 공격을 건너뜁니다.");
            OnMonsterTurnCompleted?.Invoke();
            return;
        }

        // 몬스터 공격력 가져오기
        float monsterAttack = EnemyStatManager.Instance.GetAttack();
        Debug.Log($"[MonsterTurnHandler] 몬스터 공격! 공격력: {monsterAttack}");

        // 몬스터 공격 애니메이션 재생
        if (CombatAnimationManager.Instance != null)
        {
            CombatAnimationManager.Instance.PlayEnemyAttackAnimation();
        }

        // 실제 데미지 계산 (방어력 적용)
        float actualDamage = monsterAttack;
        if (PlayerStatManager.Instance != null)
        {
            float defense = PlayerStatManager.Instance.GetDefense();
            actualDamage = Mathf.Max(1f, monsterAttack - defense);
        }

        // 데미지 텍스트 표시
        if (DamageTextManager.Instance != null)
        {
            DamageTextManager.Instance.ShowPlayerDamage(actualDamage);
        }

        // 플레이어에게 데미지 적용 (이미 방어력이 적용된 actualDamage 사용)
        PlayerStatManager.Instance.ApplyHealthDelta(actualDamage, applyDefense: false);

        // 몬스터 턴 완료 알림
        OnMonsterTurnCompleted?.Invoke();
    }

    /// <summary>
    /// 공격 딜레이 설정
    /// </summary>
    public void SetAttackDelay(float delay)
    {
        attackDelay = delay;
    }
}

