using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 전투 애니메이션 관리자: 플레이어와 몬스터의 공격 애니메이션을 처리합니다.
/// </summary>
public class CombatAnimationManager : MonoBehaviour
{
    public static CombatAnimationManager Instance;

    [Header("UI 이미지 참조")]
    [SerializeField] private Image playerImage;      // 플레이어 이미지
    [SerializeField] private Image enemyImage;       // 몬스터 이미지

    [Header("애니메이션 설정")]
    [SerializeField] private float attackDistance = 50f;    // 공격 시 이동 거리 (픽셀)
    [SerializeField] private float attackDuration = 0.2f;     // 공격 이동 시간
    [SerializeField] private float returnDuration = 0.15f;   // 원위치 복귀 시간

    private Vector2 playerOriginalPosition;   // 플레이어 원래 위치
    private Vector2 enemyOriginalPosition;   // 몬스터 원래 위치
    private bool isPlayerAnimating = false;   // 플레이어 애니메이션 진행 중 여부
    private bool isEnemyAnimating = false;    // 몬스터 애니메이션 진행 중 여부

    private void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // 이미지 자동 찾기 (Inspector에서 할당되지 않은 경우)
        if (!playerImage)
        {
            PlayerHealthBarUI playerHealthBar = FindObjectOfType<PlayerHealthBarUI>();
            if (playerHealthBar != null)
            {
                playerImage = playerHealthBar.GetPlayerImage();
            }
        }

        if (!enemyImage)
        {
            EnemyHealthBarUI enemyHealthBar = FindObjectOfType<EnemyHealthBarUI>();
            if (enemyHealthBar != null)
            {
                enemyImage = enemyHealthBar.GetEnemyImage();
            }
        }

        // 원래 위치 저장
        UpdateOriginalPositions();
    }

    /// <summary>
    /// 원래 위치 업데이트 (이미지가 나중에 설정될 수 있으므로)
    /// </summary>
    private void UpdateOriginalPositions()
    {
        if (playerImage != null)
        {
            playerOriginalPosition = playerImage.rectTransform.anchoredPosition;
        }

        if (enemyImage != null)
        {
            enemyOriginalPosition = enemyImage.rectTransform.anchoredPosition;
        }
    }

    /// <summary>
    /// 플레이어 이미지 설정
    /// </summary>
    public void SetPlayerImage(Image image)
    {
        playerImage = image;
        if (playerImage != null)
        {
            playerOriginalPosition = playerImage.rectTransform.anchoredPosition;
            Debug.Log($"[CombatAnimationManager] 플레이어 이미지 설정 완료: {playerImage.gameObject.name}");
        }
    }

    /// <summary>
    /// 몬스터 이미지 설정
    /// </summary>
    public void SetEnemyImage(Image image)
    {
        enemyImage = image;
        if (enemyImage != null)
        {
            enemyOriginalPosition = enemyImage.rectTransform.anchoredPosition;
            Debug.Log($"[CombatAnimationManager] 몬스터 이미지 설정 완료: {enemyImage.gameObject.name}");
        }
    }

    /// <summary>
    /// 플레이어 공격 애니메이션 (x 양수 방향으로 이동 후 복귀)
    /// </summary>
    public void PlayPlayerAttackAnimation()
    {
        if (playerImage == null)
        {
            Debug.LogWarning("[CombatAnimationManager] 플레이어 이미지를 찾을 수 없습니다.");
            return;
        }

        StartCoroutine(PlayerAttackCoroutine());
    }

    /// <summary>
    /// 몬스터 공격 애니메이션 (x 음수 방향으로 이동 후 복귀)
    /// </summary>
    public void PlayEnemyAttackAnimation()
    {
        if (enemyImage == null)
        {
            Debug.LogWarning("[CombatAnimationManager] 몬스터 이미지를 찾을 수 없습니다.");
            return;
        }

        StartCoroutine(EnemyAttackCoroutine());
    }

    /// <summary>
    /// 플레이어 공격 코루틴
    /// </summary>
    private IEnumerator PlayerAttackCoroutine()
    {
        if (playerImage == null) yield break;

        isPlayerAnimating = true;

        RectTransform rectTransform = playerImage.rectTransform;
        Vector2 startPos = rectTransform.anchoredPosition;  // 현재 위치에서 시작 (여러 공격 대응)
        Vector2 targetPos = playerOriginalPosition + new Vector2(attackDistance, 0f);  // x 양수 방향

        // 공격 이동
        float elapsed = 0f;
        while (elapsed < attackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / attackDuration;
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        rectTransform.anchoredPosition = targetPos;

        // 원위치 복귀
        elapsed = 0f;
        Vector2 returnStartPos = targetPos;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            rectTransform.anchoredPosition = Vector2.Lerp(returnStartPos, playerOriginalPosition, t);
            yield return null;
        }

        rectTransform.anchoredPosition = playerOriginalPosition;
        isPlayerAnimating = false;
    }

    /// <summary>
    /// 몬스터 공격 코루틴
    /// </summary>
    private IEnumerator EnemyAttackCoroutine()
    {
        if (enemyImage == null) yield break;

        isEnemyAnimating = true;

        RectTransform rectTransform = enemyImage.rectTransform;
        Vector2 startPos = rectTransform.anchoredPosition;  // 현재 위치에서 시작 (여러 공격 대응)
        Vector2 targetPos = enemyOriginalPosition + new Vector2(-attackDistance, 0f);  // x 음수 방향

        // 공격 이동
        float elapsed = 0f;
        while (elapsed < attackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / attackDuration;
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        rectTransform.anchoredPosition = targetPos;

        // 원위치 복귀
        elapsed = 0f;
        Vector2 returnStartPos = targetPos;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            rectTransform.anchoredPosition = Vector2.Lerp(returnStartPos, enemyOriginalPosition, t);
            yield return null;
        }

        rectTransform.anchoredPosition = enemyOriginalPosition;
        isEnemyAnimating = false;
    }

    /// <summary>
    /// 원래 위치로 즉시 복귀 (애니메이션 중단 시 사용)
    /// </summary>
    public void ResetPositions()
    {
        if (playerImage != null)
        {
            playerImage.rectTransform.anchoredPosition = playerOriginalPosition;
        }
        if (enemyImage != null)
        {
            enemyImage.rectTransform.anchoredPosition = enemyOriginalPosition;
        }
        isPlayerAnimating = false;
        isEnemyAnimating = false;
    }
}

