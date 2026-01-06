using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 데미지 텍스트 매니저: 데미지 텍스트를 생성하고 관리합니다.
/// </summary>
public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance;

    [Header("프리팹")]
    [SerializeField] private GameObject damageTextPrefab;  // 데미지 텍스트 프리팹

    [Header("설정")]
    [SerializeField] private Transform playerDamageSpawnPoint;   // 플레이어 데미지 표시 위치
    [SerializeField] private Transform enemyDamageSpawnPoint;    // 몬스터 데미지 표시 위치
    [SerializeField] private Canvas targetCanvas;                // UI 캔버스 (자동 찾기)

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
        // 캔버스 자동 찾기
        if (!targetCanvas)
        {
            targetCanvas = FindObjectOfType<Canvas>();
        }

        if (targetCanvas == null)
        {
            Debug.LogError("[DamageTextManager] Canvas를 찾을 수 없습니다! Canvas가 씬에 있는지 확인하세요.");
        }
        else
        {
            Debug.Log($"[DamageTextManager] Canvas 찾음: {targetCanvas.name}");
        }

        // 프리팹이 없으면 기본 텍스트 생성
        if (!damageTextPrefab)
        {
            CreateDefaultPrefab();
            Debug.Log("[DamageTextManager] 기본 데미지 텍스트 프리팹 자동 생성됨");
        }
        else
        {
            Debug.Log($"[DamageTextManager] 데미지 텍스트 프리팹 할당됨: {damageTextPrefab.name}");
        }
    }

    /// <summary>
    /// 기본 데미지 텍스트 프리팹 생성
    /// </summary>
    private void CreateDefaultPrefab()
    {
        GameObject prefab = new GameObject("DamageText");
        RectTransform rectTransform = prefab.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(100f, 50f);

        TMP_Text text = prefab.AddComponent<TextMeshProUGUI>();
        text.text = "0";
        text.fontSize = 36f;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;

        prefab.AddComponent<DamageText>();
        damageTextPrefab = prefab;
    }

    /// <summary>
    /// 플레이어에게 데미지 표시
    /// </summary>
    public void ShowPlayerDamage(float damage, bool isHeal = false)
    {
        Debug.Log($"[DamageTextManager] ShowPlayerDamage 호출: {damage}, isHeal: {isHeal}");
        Vector2 spawnPosition = GetPlayerSpawnPosition();
        ShowDamage(damage, spawnPosition, isHeal);
    }

    /// <summary>
    /// 몬스터에게 데미지 표시
    /// </summary>
    public void ShowEnemyDamage(float damage, bool isHeal = false)
    {
        Debug.Log($"[DamageTextManager] ShowEnemyDamage 호출: {damage}, isHeal: {isHeal}");
        Vector2 spawnPosition = GetEnemySpawnPosition();
        ShowDamage(damage, spawnPosition, isHeal);
    }

    /// <summary>
    /// 데미지 텍스트 생성 및 표시
    /// </summary>
    private void ShowDamage(float damage, Vector2 worldPosition, bool isHeal)
    {
        Debug.Log($"[DamageTextManager] ShowDamage 호출: damage={damage}, worldPosition={worldPosition}, isHeal={isHeal}");
        
        if (damageTextPrefab == null)
        {
            Debug.LogError("[DamageTextManager] 프리팹을 찾을 수 없습니다!");
            return;
        }
        
        if (targetCanvas == null)
        {
            Debug.LogError("[DamageTextManager] Canvas를 찾을 수 없습니다!");
            return;
        }

        GameObject damageTextObj = Instantiate(damageTextPrefab, targetCanvas.transform);
        Debug.Log($"[DamageTextManager] 데미지 텍스트 인스턴스 생성: {damageTextObj.name}");
        
        DamageText damageText = damageTextObj.GetComponent<DamageText>();
        
        if (damageText == null)
        {
            Debug.LogWarning("[DamageTextManager] DamageText 컴포넌트를 찾을 수 없어 추가합니다.");
            damageText = damageTextObj.AddComponent<DamageText>();
        }

        // UI 좌표로 변환 (worldPosition이 이미 UI 좌표일 수 있음)
        Vector2 localPoint;
        
        // Canvas의 Render Mode에 따라 다르게 처리
        if (targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            // Screen Space Overlay: worldPosition이 이미 스크린 좌표
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                targetCanvas.transform as RectTransform,
                worldPosition,
                null,  // Screen Space Overlay는 카메라가 없음
                out localPoint
            );
        }
        else
        {
            // Screen Space Camera 또는 World Space: 월드 좌표를 UI 좌표로 변환
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
                targetCanvas.worldCamera != null ? targetCanvas.worldCamera : Camera.main,
                worldPosition
            );
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                targetCanvas.transform as RectTransform,
                screenPoint,
                targetCanvas.worldCamera,
                out localPoint
            );
        }

        Debug.Log($"[DamageTextManager] UI 좌표 변환: {localPoint}");
        damageText.ShowDamage(damage, localPoint, isHeal);
    }

    /// <summary>
    /// 플레이어 데미지 스폰 위치 가져오기
    /// </summary>
    private Vector2 GetPlayerSpawnPosition()
    {
        if (playerDamageSpawnPoint != null)
        {
            Debug.Log($"[DamageTextManager] 플레이어 스폰 포인트 사용: {playerDamageSpawnPoint.position}");
            return playerDamageSpawnPoint.position;
        }

        // PlayerHealthBarUI에서 플레이어 이미지 위치 가져오기
        PlayerHealthBarUI playerHealthBar = FindObjectOfType<PlayerHealthBarUI>();
        if (playerHealthBar != null)
        {
            Image playerImage = playerHealthBar.GetPlayerImage();
            if (playerImage != null)
            {
                Vector2 pos = playerImage.rectTransform.position;
                Debug.Log($"[DamageTextManager] 플레이어 이미지 위치 사용: {pos}");
                return pos;
            }
            else
            {
                Debug.LogWarning("[DamageTextManager] 플레이어 이미지를 찾을 수 없습니다.");
            }
        }
        else
        {
            Debug.LogWarning("[DamageTextManager] PlayerHealthBarUI를 찾을 수 없습니다.");
        }

        // 기본 위치
        Vector2 defaultPos = new Vector2(Screen.width * 0.25f, Screen.height * 0.5f);
        Debug.Log($"[DamageTextManager] 기본 위치 사용: {defaultPos}");
        return defaultPos;
    }

    /// <summary>
    /// 몬스터 데미지 스폰 위치 가져오기
    /// </summary>
    private Vector2 GetEnemySpawnPosition()
    {
        if (enemyDamageSpawnPoint != null)
        {
            Debug.Log($"[DamageTextManager] 몬스터 스폰 포인트 사용: {enemyDamageSpawnPoint.position}");
            return enemyDamageSpawnPoint.position;
        }

        // EnemyHealthBarUI에서 몬스터 이미지 위치 가져오기
        EnemyHealthBarUI enemyHealthBar = FindObjectOfType<EnemyHealthBarUI>();
        if (enemyHealthBar != null)
        {
            Image enemyImage = enemyHealthBar.GetEnemyImage();
            if (enemyImage != null)
            {
                Vector2 pos = enemyImage.rectTransform.position;
                Debug.Log($"[DamageTextManager] 몬스터 이미지 위치 사용: {pos}");
                return pos;
            }
            else
            {
                Debug.LogWarning("[DamageTextManager] 몬스터 이미지를 찾을 수 없습니다.");
            }
        }
        else
        {
            Debug.LogWarning("[DamageTextManager] EnemyHealthBarUI를 찾을 수 없습니다.");
        }

        // 기본 위치
        Vector2 defaultPos = new Vector2(Screen.width * 0.75f, Screen.height * 0.5f);
        Debug.Log($"[DamageTextManager] 기본 위치 사용: {defaultPos}");
        return defaultPos;
    }
}

