using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance;

    [Header("스킬 데이터")]
    public SkillDatabase skillDatabase;  // 전체 카드 풀 (랜덤 스킬 생성용)

    [Header("손패 (Hand) - 현재 손에 든 카드")]
    public List<SkillButton> skillButtons = new List<SkillButton>();  // 손패 버튼들

    [Header("덱 (Deck) - Action2에서 사용 가능한 카드 모음")]
    public int deckSize = 10;  // 덱 최대 크기
    private List<SkillCard> deck = new List<SkillCard>();  // 덱: Action2에서 사용 가능한 카드 모음
    
    [Header("덱 UI")]
    public List<Image> deckImageList = new List<Image>();  // 덱 아이콘 표시용
    public List<TMP_Text> deckTextList = new List<TMP_Text>();  // 덱 텍스트 표시용

    // 덱이 꽉 찼을 때 발생하는 이벤트
    public System.Action OnDeckFull;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("[SkillManager] SkillManager 인스턴스 초기화 완료");
        }
        else
        {
            Debug.LogWarning($"[SkillManager] 중복 인스턴스 감지. 기존 인스턴스 유지. (새 인스턴스: {gameObject.name})");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // 초기 스킬 할당 (첫 시작 시)
        AssignRandomSkillsToButtons();
    }

    void OnDestroy()
    {
        // 씬 전환 시 Instance를 null로 설정
        if (Instance == this)
        {
            Instance = null;
            Debug.Log("[SkillManager] SkillManager 인스턴스 해제");
        }
    }

    // GameStateMachine에서 SkillReset 상태일 때 호출
    public void InitializeSkills()
    {
        // 비어있는 버튼에만 스킬 할당
        AssignRandomSkillsToButtons();
    }

    // 비어있는 손패 슬롯에만 랜덤 스킬 할당 (SkillReset 시 호출)
    public void AssignRandomSkillsToButtons()
    {
        if (skillDatabase == null)
        {
            Debug.LogWarning("SkillManager: SkillDatabase가 비어 있습니다.");
            return;
        }

        int assignedCount = 0;
        foreach (var button in skillButtons)
        {
            if (button != null)
            {
                // 비어있는 손패 슬롯에만 랜덤 스킬 할당
                if (button.assignedSkill == null)
                {
                    SkillCard randomSkill = skillDatabase.CreateRandomInstance();
                    button.AssignSkill(randomSkill);
                    assignedCount++;
                }
            }
        }

        Debug.Log($"SkillManager: {assignedCount}개의 비어있는 손패 슬롯에 스킬 할당");
        
        // 각 버튼의 Image 할당 상태 확인
        for (int i = 0; i < skillButtons.Count; i++)
        {
            if (skillButtons[i] != null)
            {
                string iconStatus = skillButtons[i].skillIconImage != null 
                    ? $"할당됨 ({skillButtons[i].skillIconImage.gameObject.name})" 
                    : "할당 안됨";
                string bgStatus = skillButtons[i].buttonBackgroundImage != null 
                    ? $"할당됨 ({skillButtons[i].buttonBackgroundImage.gameObject.name})" 
                    : "할당 안됨";
                Debug.Log($"[SkillManager] 버튼 {i}: 아이콘 Image = {iconStatus}, 배경 Image = {bgStatus}");
            }
        }
        
        UpdateDeckDisplay();
    }

    // 특정 버튼에 랜덤 스킬 할당
    public void AssignRandomSkillToButton(int buttonIndex)
    {
        if (skillDatabase == null)
        {
            Debug.LogWarning("SkillManager: SkillDatabase가 비어 있습니다.");
            return;
        }

        if (buttonIndex < 0 || buttonIndex >= skillButtons.Count)
        {
            Debug.LogWarning($"SkillManager: 버튼 인덱스 {buttonIndex}가 유효하지 않습니다.");
            return;
        }

        if (skillButtons[buttonIndex] != null)
        {
            SkillCard randomSkill = skillDatabase.CreateRandomInstance();
            skillButtons[buttonIndex].AssignSkill(randomSkill);
        }
    }

    // 버튼 클릭 처리 (SkillButton에서 호출)
    public void OnSkillButtonClicked(int buttonIndex)
    {
        if (buttonIndex < 0 || buttonIndex >= skillButtons.Count)
        {
            Debug.LogWarning($"SkillManager: 버튼 인덱스 {buttonIndex}가 유효하지 않습니다.");
            return;
        }

        SkillButton button = skillButtons[buttonIndex];
        if (button == null)
        {
            Debug.LogWarning($"SkillManager: 버튼 {buttonIndex}가 null입니다.");
            return;
        }

        // GameStateMachine의 현재 상태 확인
        if (GameStateMachine.Instance == null)
        {
            Debug.LogWarning("[SkillManager] GameStateMachine.Instance가 null입니다. FindObjectOfType으로 찾기 시도...");
            GameStateMachine found = FindObjectOfType<GameStateMachine>();
            if (found == null)
            {
                Debug.LogError("[SkillManager] 씬에 GameStateMachine이 없습니다! 씬에 GameStateMachine 컴포넌트가 있는 GameObject가 있는지 확인하세요.");
                return;
            }
        }

        GameStateMachine.GameState currentState = GameStateMachine.Instance.GetState();

        // 손패에 할당된 스킬이 있어야 함
        if (button.assignedSkill == null)
        {
            Debug.LogWarning($"SkillManager: 손패 버튼 {buttonIndex}에 할당된 스킬이 없습니다.");
            return;
        }

        // 스킬 선택은 Action2에서만 가능
        if (currentState != GameStateMachine.GameState.Action2_Active)
        {
            Debug.LogWarning($"[SkillManager] 스킬 선택은 행동2(Action2_Active)에서만 가능합니다. 현재 상태: {currentState}");
            return;
        }

        // Action2: 손패의 카드를 직접 사용
        UseCardFromHand(buttonIndex);
    }

    // 손패 슬롯 비우기
    private void ClearSkillButton(int buttonIndex)
    {
        if (buttonIndex < 0 || buttonIndex >= skillButtons.Count)
            return;

        SkillButton button = skillButtons[buttonIndex];
        if (button != null)
        {
            button.AssignSkill(null);
            Debug.Log($"SkillManager: 손패 슬롯 {buttonIndex} 비움");
        }
    }

    // Action1: 손패에서 선택한 카드를 덱에 추가
    private void AddCardToDeck(SkillCard skill)
    {
        // 덱 크기 체크
        if (deck.Count < deckSize)
        {
            deck.Add(skill);
            Debug.Log($"손패에서 덱으로 카드 추가: {skill.targetStat} {skill.value} (덱 크기: {deck.Count}/{deckSize})");
        }
        else
        {
            Debug.Log("덱이 꽉 찼습니다!");
            OnDeckFull?.Invoke(); // 이벤트 발생
        }

        UpdateDeckDisplay();
    }

    // Action2: 손패의 카드를 직접 사용
    private void UseCardFromHand(int buttonIndex)
    {
        if (buttonIndex < 0 || buttonIndex >= skillButtons.Count)
        {
            Debug.LogWarning($"SkillManager: 손패 버튼 인덱스 {buttonIndex}가 유효하지 않습니다.");
            return;
        }

        SkillButton button = skillButtons[buttonIndex];
        if (button == null || button.assignedSkill == null)
        {
            Debug.LogWarning($"SkillManager: 손패 버튼 {buttonIndex}에 할당된 스킬이 없습니다.");
            return;
        }

        SkillCard usedCard = button.assignedSkill;

        // 코스트 체크
        int cardCost = usedCard.cost;
        if (PlayerManager.Instance != null && !PlayerManager.Instance.HasSufficientCost(cardCost))
        {
            Debug.Log($"코스트가 부족합니다. 필요: {cardCost}, 현재: {PlayerManager.Instance.GetCurrentCost()}");
            return;
        }

        // 코스트 소모
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.ConsumeCost(cardCost);
        }

        Debug.Log($"손패 카드 사용: {usedCard.targetStat} {usedCard.value}, 코스트: {usedCard.cost}");

        // 공격 카드인지 확인 (즉시 데미지)
        if (usedCard.IsAttackCard())
        {
            // 공격 카드: 적에게 즉시 데미지
            if (EnemyStatManager.Instance != null)
            {
                float attackDamage = usedCard.value;
                EnemyStatManager.Instance.HitMonster(attackDamage, applyDefense: true);
                Debug.Log($"적에게 데미지: {attackDamage}");
            }
            else
            {
                Debug.LogWarning("EnemyStatManager 인스턴스를 찾을 수 없습니다.");
            }
        }
        else
        {
            // 버프 카드: 플레이어에게 버프 적용
            if (PlayerStatManager.Instance != null)
            {
                PlayerStatManager.Instance.Buffs.Add(usedCard);
                Debug.Log($"버프 적용: {usedCard.targetStat} {usedCard.value}");
            }
            else
            {
                Debug.LogWarning("PlayerStatManager 인스턴스를 찾을 수 없습니다.");
            }
        }

        // 사용한 손패 슬롯 비우기 (다음 SkillReset 때 채워짐)
        ClearSkillButton(buttonIndex);
    }

    // Action2: 덱에서 카드 사용 (덱 카드 버튼에서 호출)
    public void UseCardFromDeck(int deckIndex)
    {
        // 덱 범위 체크
        if (deckIndex < 0 || deckIndex >= deck.Count)
        {
            Debug.LogWarning($"덱 인덱스 {deckIndex}가 유효하지 않습니다. (덱 크기: {deck.Count})");
            return;
        }

        // 코스트 체크
        int cardCost = deck[deckIndex].cost;
        if (PlayerManager.Instance != null && !PlayerManager.Instance.HasSufficientCost(cardCost))
        {
            Debug.Log($"코스트가 부족합니다. 필요: {cardCost}, 현재: {PlayerManager.Instance.GetCurrentCost()}");
            return;
        }

        // 덱에서 카드 가져오기
        SkillCard usedCard = deck[deckIndex];
        deck.RemoveAt(deckIndex);
        Debug.Log($"카드 사용: {usedCard.targetStat} {usedCard.value}, 코스트: {usedCard.cost}");

        // 코스트 소모
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.ConsumeCost(cardCost);
        }

        // 공격 카드인지 확인 (즉시 데미지)
        if (usedCard.IsAttackCard())
        {
            // 공격 카드: 적에게 즉시 데미지
            if (EnemyStatManager.Instance != null)
            {
                float attackDamage = usedCard.value;
                EnemyStatManager.Instance.HitMonster(attackDamage, applyDefense: true);
                Debug.Log($"적에게 데미지: {attackDamage}");
            }
            else
            {
                Debug.LogWarning("EnemyStatManager 인스턴스를 찾을 수 없습니다.");
            }
        }
        else
        {
            // 버프 카드: 플레이어에게 버프 적용
            if (PlayerStatManager.Instance != null)
            {
                PlayerStatManager.Instance.Buffs.Add(usedCard);
                Debug.Log($"버프 적용: {usedCard.targetStat} {usedCard.value}");
            }
            else
            {
                Debug.LogWarning("PlayerStatManager 인스턴스를 찾을 수 없습니다.");
            }
        }

        // 덱 UI 업데이트
        UpdateDeckDisplay();
    }

    // 덱 표시 업데이트
    public void UpdateDeckDisplay()
    {
        int displayCount = Mathf.Min(deck.Count, deckImageList.Count, deckTextList.Count);

        // 덱 카드 표시
        for (int i = 0; i < displayCount; i++)
        {
            if (deck[i] != null)
            {
                if (deckImageList[i] != null && deck[i].sp != null)
                    deckImageList[i].sprite = deck[i].sp;
                if (deckTextList[i] != null)
                    deckTextList[i].text = deck[i].targetStat.ToString();
            }
        }

        // 남은 슬롯 비우기
        for (int i = displayCount; i < deckImageList.Count; i++)
        {
            if (deckImageList[i] != null)
                deckImageList[i].sprite = null;
            if (i < deckTextList.Count && deckTextList[i] != null)
                deckTextList[i].text = "";
        }
    }

    // 덱 관리 메서드들 (외부 접근용)
    
    /// <summary>
    /// 현재 덱의 카드 목록을 반환합니다
    /// </summary>
    public List<SkillCard> ShowDeck()
    {
        return deck;
    }

    /// <summary>
    /// 덱 초기화 (선택사항: 새로운 턴 시작 시)
    /// </summary>
    public void ClearDeck()
    {
        deck.Clear();
        UpdateDeckDisplay();
        Debug.Log("덱 초기화");
    }
}

