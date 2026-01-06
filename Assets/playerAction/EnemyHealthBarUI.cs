using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 몬스터 HP 바 UI: EnemyStatManager의 체력 변화를 실시간으로 표시합니다.
/// </summary>
public class EnemyHealthBarUI : MonoBehaviour
{
    [Header("대상")]
    [SerializeField] private EnemyStatManager target;   // 몬스터 스탯 매니저

    [Header("UI 컴포넌트")]
    [SerializeField] private Slider slider;             // HP 바 (0~1 범위)
    [SerializeField] private TMP_Text hpText;           // "현재/최대" 텍스트 (옵션)
    [SerializeField] private TMP_Text nameText;         // 몬스터 이름 표시 (옵션)
    [SerializeField] private Image enemyImage;          // 몬스터 이미지 (옵션)
    [SerializeField] private TMP_Text descriptionText;  // 몬스터 설명 텍스트 (옵션)

    [Header("애니메이션 설정")]
    [SerializeField] private float smoothTime = 0.12f;  // HP 바 부드럽게 줄이기 속도

    private float targetValue;  // 목표 HP 비율 (0~1)
    private float vel;          // SmoothDamp용 속도
    private bool isSubscribed = false;  // 이벤트 구독 여부

    void Awake()
    {
        // 자동으로 컴포넌트 찾기
        if (!slider) slider = GetComponentInChildren<Slider>(true);
        
        // TMP_Text 컴포넌트들을 모두 찾아서 구분
        TMP_Text[] allTexts = GetComponentsInChildren<TMP_Text>(true);
        if (allTexts != null && allTexts.Length > 0)
        {
            // hpText와 nameText를 구분하여 할당
            // 첫 번째 TMP_Text는 hpText로, 두 번째는 nameText로 할당
            // (Inspector에서 직접 할당하는 것을 권장)
            if (!hpText && allTexts.Length > 0)
            {
                hpText = allTexts[0];
            }
            if (!nameText && allTexts.Length > 1)
            {
                // hpText가 아닌 다른 TMP_Text를 nameText로 할당
                for (int i = 0; i < allTexts.Length; i++)
                {
                    if (allTexts[i] != hpText)
                    {
                        nameText = allTexts[i];
                        break;
                    }
                }
            }
        }
        
        if (!enemyImage) enemyImage = GetComponentInChildren<Image>(true);
        
        // target이 할당되지 않았으면 싱글톤 인스턴스 사용
        if (!target)
        {
            target = EnemyStatManager.Instance;
        }
    }

    void Start()
    {
        // Start 시점에 다시 한 번 찾기 (EnemyStatManager가 초기화된 후)
        if (!target)
        {
            target = EnemyStatManager.Instance;
        }
        
        // EnemyStatManager가 초기화된 후 시각적 요소 초기화
        if (target != null)
        {
            UpdateEnemyVisuals();
        }
        
        // CombatAnimationManager에 몬스터 이미지 등록
        if (CombatAnimationManager.Instance != null && enemyImage != null)
        {
            CombatAnimationManager.Instance.SetEnemyImage(enemyImage);
        }
        
        SubscribeToEvents();
    }

    void OnEnable()
    {
        // OnEnable 시점에 target이 없으면 다시 찾기 (스크립트 실행 순서 문제 대응)
        if (!target)
        {
            target = EnemyStatManager.Instance;
        }
        
        // EnemyStatManager가 있으면 시각적 요소 초기화
        if (target != null)
        {
            UpdateEnemyVisuals();
        }
        
        SubscribeToEvents();
    }

    /// <summary>
    /// EnemyStatManager 이벤트 구독
    /// </summary>
    private void SubscribeToEvents()
    {
        if (target != null && !isSubscribed)
        {
            target.OnHealthChanged += HandleHealthChanged;
            target.OnDied += OnEnemyDied;
            target.OnStageChanged += OnStageChanged;
            isSubscribed = true;
            
            // 초기값 세팅
            HandleHealthChanged(target.CurrentHP, target.GetMaxHP(target.CurrentStage));
            UpdateEnemyVisuals();
            
            Debug.Log("[EnemyHealthBarUI] EnemyStatManager 이벤트 구독 완료");
        }
        else if (target == null)
        {
            Debug.LogWarning("[EnemyHealthBarUI] EnemyStatManager를 찾을 수 없습니다!");
        }
    }

    void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    /// <summary>
    /// EnemyStatManager 이벤트 구독 해제
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (target != null && isSubscribed)
        {
            target.OnHealthChanged -= HandleHealthChanged;
            target.OnDied -= OnEnemyDied;
            target.OnStageChanged -= OnStageChanged;
            isSubscribed = false;
        }
    }

    void Update()
    {
        if (!slider) return;
        
        // HP 바를 부드럽게 업데이트
        slider.value = Mathf.SmoothDamp(slider.value, targetValue, ref vel, smoothTime);
    }

    /// <summary>
    /// 체력 변경 이벤트 핸들러
    /// </summary>
    void HandleHealthChanged(float currentHP, float maxHP)
    {
        maxHP = Mathf.Max(1f, maxHP);  // 0으로 나누기 방지
        targetValue = Mathf.Clamp01(currentHP / maxHP);
        
        // HP 텍스트 업데이트 (nameText와 구분하여 hpText만 업데이트)
        if (hpText != null && hpText != nameText)  // nameText와 다른 경우에만 업데이트
        {
            hpText.text = $"{Mathf.CeilToInt(currentHP)}/{Mathf.CeilToInt(maxHP)}";
        }
    }

    /// <summary>
    /// 몬스터 사망 이벤트 핸들러
    /// </summary>
    void OnEnemyDied()
    {
        Debug.Log("[EnemyHealthBarUI] 몬스터 사망!");
        // 필요시 사망 UI 표시 등 추가 처리 가능
    }

    /// <summary>
    /// 스테이지 변경 이벤트 핸들러 (다음 몬스터로 전환)
    /// </summary>
    void OnStageChanged(int newStage)
    {
        if (target != null)
        {
            // 새로운 몬스터의 텍스트와 이미지 업데이트
            UpdateEnemyVisuals();
            Debug.Log($"[EnemyHealthBarUI] 스테이지 변경: Stage {newStage} - {target.GetCurrentEnemyName()}");
        }
    }

    /// <summary>
    /// 외부에서 타겟을 주입할 때 사용
    /// </summary>
    public void SetTarget(EnemyStatManager newTarget)
    {
        // 기존 구독 해제
        UnsubscribeFromEvents();
        
        // 새 타겟 설정
        target = newTarget;
        isSubscribed = false;  // 구독 상태 초기화
        
        // 새 타겟에 구독
        SubscribeToEvents();
    }

    /// <summary>
    /// 이름 텍스트 설정 (옵션)
    /// </summary>
    public void SetName(string name)
    {
        if (nameText != null)
        {
            nameText.text = name;
        }
    }

    /// <summary>
    /// 몬스터 이미지 설정 (옵션)
    /// </summary>
    public void SetEnemyImage(Sprite sprite)
    {
        if (enemyImage != null)
        {
            enemyImage.sprite = sprite;
            // 스프라이트가 null이면 이미지를 비활성화
            enemyImage.enabled = sprite != null;
        }
    }

    /// <summary>
    /// 몬스터 이미지 컴포넌트 반환 (CombatAnimationManager에서 사용)
    /// </summary>
    public Image GetEnemyImage()
    {
        return enemyImage;
    }

    /// <summary>
    /// 몬스터 설명 텍스트 설정 (옵션)
    /// </summary>
    public void SetDescription(string description)
    {
        if (descriptionText != null)
        {
            descriptionText.text = description;
            // 설명이 비어있으면 텍스트를 비활성화
            descriptionText.gameObject.SetActive(!string.IsNullOrEmpty(description));
        }
    }

    /// <summary>
    /// 몬스터의 시각적 요소 전체 업데이트 (이름, 이미지, 설명)
    /// </summary>
    public void UpdateEnemyVisuals()
    {
        if (target == null) return;

        // 이름 업데이트
        SetName(target.GetCurrentEnemyName());
        
        // 이미지 업데이트
        SetEnemyImage(target.GetCurrentEnemySprite());
        
        // 설명 업데이트
        SetDescription(target.GetCurrentEnemyDescription());
    }
}
