using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 플레이어 HP 바 UI: PlayerStatManager의 체력 변화를 실시간으로 표시합니다.
/// </summary>
public class PlayerHealthBarUI : MonoBehaviour
{
    [Header("대상")]
    [SerializeField] private PlayerStatManager target;   // 플레이어 스탯 매니저

    [Header("UI 컴포넌트")]
    [SerializeField] private Slider slider;             // HP 바 (0~1 범위)
    [SerializeField] private TMP_Text hpText;           // "현재/최대" 텍스트 (옵션)
    [SerializeField] private TMP_Text nameText;         // "플레이어" 또는 이름 표시 (옵션)
    [SerializeField] private Image playerImage;         // 플레이어 이미지 (옵션)

    [Header("애니메이션 설정")]
    [SerializeField] private float smoothTime = 0.12f;  // HP 바 부드럽게 줄이기 속도

    private float targetValue;  // 목표 HP 비율 (0~1)
    private float vel;          // SmoothDamp용 속도

    void Awake()
    {
        // 자동으로 컴포넌트 찾기
        if (!slider) slider = GetComponentInChildren<Slider>(true);
        if (!hpText) hpText = GetComponentInChildren<TMP_Text>(true);
        if (!playerImage) playerImage = GetComponentInChildren<Image>(true);
        
        // target이 할당되지 않았으면 싱글톤 인스턴스 사용
        if (!target)
        {
            target = PlayerStatManager.Instance;
        }
    }

    void Start()
    {
        // CombatAnimationManager에 플레이어 이미지 등록
        if (CombatAnimationManager.Instance != null && playerImage != null)
        {
            CombatAnimationManager.Instance.SetPlayerImage(playerImage);
        }
    }

    void OnEnable()
    {
        if (target != null)
        {
            target.OnHealthChanged += HandleHealthChanged;
            target.OnDied += OnPlayerDied;
            
            // 초기값 세팅
            HandleHealthChanged(target.CurrentHP, target.GetMaxHP());
            
            Debug.Log("[PlayerHealthBarUI] PlayerStatManager 이벤트 구독 완료");
        }
        else
        {
            Debug.LogWarning("[PlayerHealthBarUI] PlayerStatManager를 찾을 수 없습니다!");
        }
    }

    void OnDisable()
    {
        if (target != null)
        {
            target.OnHealthChanged -= HandleHealthChanged;
            target.OnDied -= OnPlayerDied;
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
        
        // HP 텍스트 업데이트
        if (hpText != null)
        {
            hpText.text = $"{Mathf.CeilToInt(currentHP)}/{Mathf.CeilToInt(maxHP)}";
        }
    }

    /// <summary>
    /// 플레이어 사망 이벤트 핸들러
    /// </summary>
    void OnPlayerDied()
    {
        Debug.Log("[PlayerHealthBarUI] 플레이어 사망!");
        // 필요시 사망 UI 표시 등 추가 처리 가능
    }

    /// <summary>
    /// 외부에서 타겟을 주입할 때 사용
    /// </summary>
    public void SetTarget(PlayerStatManager newTarget)
    {
        // 기존 구독 해제
        if (target != null)
        {
            target.OnHealthChanged -= HandleHealthChanged;
            target.OnDied -= OnPlayerDied;
        }
        
        // 새 타겟 설정
        target = newTarget;
        
        if (target != null)
        {
            target.OnHealthChanged += HandleHealthChanged;
            target.OnDied += OnPlayerDied;
            HandleHealthChanged(target.CurrentHP, target.GetMaxHP());
        }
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
    /// 플레이어 이미지 컴포넌트 반환 (CombatAnimationManager에서 사용)
    /// </summary>
    public Image GetPlayerImage()
    {
        return playerImage;
    }
}

