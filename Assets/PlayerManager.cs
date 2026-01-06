using UnityEngine;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    private int currentCost = 0;
    public TMP_Text costText;

    void Awake()
    {
        // 중복 인스턴스 체크를 먼저 수행
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[PlayerManager] 중복 인스턴스 감지. 기존 인스턴스 유지. (새 인스턴스: {gameObject.name}, 기존 인스턴스: {Instance.gameObject.name})");
            // 컴포넌트만 비활성화하고 파괴 (같은 GameObject에 다른 싱글톤이 있을 수 있음)
            enabled = false;
            Destroy(this);
            return;
        }

        // 인스턴스 설정
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"[PlayerManager] PlayerManager 인스턴스 초기화 완료 (GameObject: {gameObject.name})");
        }
    }

    // ?? 이 함수가 GameData에서 코스트 값을 가져와 초기화합니다.
    public void InitializeCost()
    {
        if (GameData.Instance != null)
        {
            currentCost = GameData.Instance.diceValueFromAction1;
            Debug.Log($"행동1에서 가져온 초기 코스트: {currentCost}");
            UpdateCostUI();
        }
    }

    public void AddCost(int amount)
    {
        currentCost += amount;
        UpdateCostUI();
        Debug.Log($"코스트 {amount} 획득. 현재 코스트: {currentCost}");
    }

    public bool HasSufficientCost(int requiredCost)
    {
        return currentCost >= requiredCost;
    }

    public void ConsumeCost(int amount)
    {
        currentCost -= amount;
        UpdateCostUI();
        Debug.Log($"코스트 {amount} 소모. 남은 코스트: {currentCost}");
    }

    public void UpdateCostUI()
    {
        if (costText != null)
        {
            // "코스트:"를 "Cost:"로 변경
            costText.text = $"Cost: {currentCost}";
        }
    }

    /// <summary>
    /// 현재 코스트 반환
    /// </summary>
    public int GetCurrentCost()
    {
        return currentCost;
    }

    /// <summary>
    /// 코스트 초기화 (게임 재시작 시 사용)
    /// </summary>
    public void ResetCost()
    {
        currentCost = 0;
        UpdateCostUI();
        Debug.Log("[PlayerManager] 코스트 초기화 완료");
    }

    void OnDestroy()
    {
        // 씬 전환 시 Instance를 null로 설정
        if (Instance == this)
        {
            Instance = null;
            Debug.Log("[PlayerManager] PlayerManager 인스턴스 해제");
        }
    }
}