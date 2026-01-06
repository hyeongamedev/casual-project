using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class GameStateMachine : MonoBehaviour
{
    public static GameStateMachine Instance;
    public DiceRoller diceRoller;

    public PlayerManager playerManager;
    public Action2UIUpdater action2UIUpdater;
    public SkillManager skillManager;
    public MonsterTurnHandler monsterTurnHandler;  // 몬스터 턴 처리

    public GameObject action1UI;
    public GameObject action2UI;
    public GameObject gameOverUI;  // 게임 오버 UI

    [Header("턴 관리")]
    [SerializeField] private int turnCounter = 1;  // 현재 턴 번호
    private bool diceRolledThisTurn = false;  // 이번 턴에 주사위를 굴렸는지 여부

    // 이벤트
    public event Action<int> OnTurnCounterChanged;  // 턴 카운터 변경 시 호출

    public enum GameState
    {
        SkillReset,
        SkillSelection,
        DiceRolling,
        ResultAndState,
        Action2_Active,
        MonsterTurn,  // 몬스터 턴 (몬스터 자동 공격)
        GameOver      // 게임 오버 상태
    }

    private GameState currentState;

    void Awake()
    {
        // 중복 인스턴스 체크를 먼저 수행
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[GameStateMachine] 중복 인스턴스 감지. 기존 인스턴스 유지. (새 인스턴스: {gameObject.name}, 기존 인스턴스: {Instance.gameObject.name})");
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
            Debug.Log($"[GameStateMachine] GameStateMachine 인스턴스 초기화 완료 (GameObject: {gameObject.name})");
        }
    }

    void Start()
    {
        turnCounter = 1;
        NotifyTurnCounterChanged();
        
        // MonsterTurnHandler 이벤트 구독
        if (monsterTurnHandler != null)
        {
            monsterTurnHandler.OnMonsterTurnCompleted += OnMonsterTurnCompleted;
        }
        else
        {
            Debug.LogWarning("[GameStateMachine] MonsterTurnHandler가 할당되지 않았습니다!");
        }
        
        // PlayerStatManager의 OnDied 이벤트 구독
        if (PlayerStatManager.Instance != null)
        {
            PlayerStatManager.Instance.OnDied += OnPlayerDied;
            Debug.Log("[GameStateMachine] PlayerStatManager.OnDied 이벤트 구독 완료");
        }
        else
        {
            Debug.LogWarning("[GameStateMachine] PlayerStatManager.Instance를 찾을 수 없습니다!");
        }
        
        ChangeState(GameState.SkillReset);
    }

    void OnDestroy()
    {
        // 이벤트 구독 해제
        if (monsterTurnHandler != null)
        {
            monsterTurnHandler.OnMonsterTurnCompleted -= OnMonsterTurnCompleted;
        }
        
        // PlayerStatManager 이벤트 구독 해제
        if (PlayerStatManager.Instance != null)
        {
            PlayerStatManager.Instance.OnDied -= OnPlayerDied;
        }
        
        // 씬 전환 시 Instance를 null로 설정
        if (Instance == this)
        {
            Instance = null;
            Debug.Log("[GameStateMachine] GameStateMachine 인스턴스 해제");
        }
    }

    /// <summary>
    /// MonsterTurnHandler의 턴 완료 이벤트 핸들러
    /// </summary>
    private void OnMonsterTurnCompleted()
    {
        EndMonsterTurn();
    }

    /// <summary>
    /// 플레이어 사망 이벤트 핸들러
    /// </summary>
    private void OnPlayerDied()
    {
        Debug.Log("[GameStateMachine] 플레이어 사망! 게임 오버 상태로 전환");
        ChangeState(GameState.GameOver);
    }

    // (선택) 버튼에서 상태 분기하고 싶으면 사용
    public GameState GetState() => currentState;

    public void OnDiceButtonPushed()
    {
        Debug.Log($"[GameStateMachine] OnDiceButtonPushed 호출됨. 현재 상태: {currentState}, 주사위 사용 여부: {diceRolledThisTurn}");
        
        if (currentState != GameState.SkillSelection)
        {
            Debug.LogWarning($"[GameStateMachine] 주사위 버튼 클릭 불가: 현재 상태가 SkillSelection이 아닙니다. (현재 상태: {currentState})");
            return;
        }

        if (diceRolledThisTurn)
        {
            Debug.LogWarning("[GameStateMachine] 주사위는 행동1에서 한 번만 굴릴 수 있습니다.");
            return;
        }

        Debug.Log("[GameStateMachine] SkillSelection 상태 확인. 주사위 굴리기 시작");
        diceRolledThisTurn = true;  // 주사위 사용 표시
        ChangeState(GameState.DiceRolling);
    }

    public void OnDiceRollCompleted()
    {
        Debug.Log($"[GameStateMachine] OnDiceRollCompleted 호출됨. 현재 상태: {currentState}");
        ChangeState(GameState.ResultAndState);
    }

    public void ChangeState(GameState newState)
    {
        Debug.Log($"[GameStateMachine] 상태 전환: {currentState} → {newState}");
        currentState = newState;

        switch (currentState)
        {
            case GameState.SkillReset:
                // 비어있는 스킬 버튼 슬롯에 랜덤 스킬 할당
                if (skillManager != null)
                    skillManager.InitializeSkills();
                // 주사위 사용 여부 리셋
                diceRolledThisTurn = false;
                // UI가 통합되어 항상 활성화됨
                ChangeState(GameState.SkillSelection);
                break;

            case GameState.SkillSelection:
                Debug.Log($"[GameStateMachine] SkillSelection 상태 진입. 주사위 버튼을 누르세요. (턴 {turnCounter})");
                // 주사위 버튼 활성화 (한 번만 사용 가능)
                UpdateDiceButtonState();
                // 주사위 버튼이 활성화되어 있는지 확인
                if (diceRoller == null)
                {
                    Debug.LogWarning("[GameStateMachine] diceRoller가 할당되지 않았습니다!");
                }
                break;

            case GameState.DiceRolling:
                Debug.Log("[GameStateMachine] 주사위 굴리기 시작");
                if (diceRoller != null)
                {
                    diceRoller.RollAndDisplayResult();
                }
                else
                {
                    Debug.LogError("[GameStateMachine] diceRoller가 할당되지 않았습니다!");
                }
                break;

            case GameState.ResultAndState:
                Debug.Log("[GameStateMachine] ResultAndState 상태 진입. Action2로 전환 시작");
                EndAction1AndStartAction2();
                break;

            case GameState.Action2_Active:
                // UI가 통합되어 항상 활성화됨 (action1UI/action2UI 활성화/비활성화 불필요)

                Debug.Log("[GameStateMachine] Action2_Active 상태 진입. 코스트 초기화 및 UI 업데이트");
                if (playerManager != null)
                {
                    playerManager.InitializeCost();
                    Debug.Log("[GameStateMachine] PlayerManager.InitializeCost() 호출 완료");
                }
                else
                {
                    Debug.LogWarning("[GameStateMachine] playerManager가 할당되지 않았습니다!");
                }
                
                if (action2UIUpdater != null)
                {
                    action2UIUpdater.UpdateCostUI();
                    Debug.Log("[GameStateMachine] Action2UIUpdater.UpdateCostUI() 호출 완료");
                }
                else
                {
                    Debug.LogWarning("[GameStateMachine] action2UIUpdater가 할당되지 않았습니다!");
                }
                
                Debug.Log("행동2 활성화: 스킬(카드) 사용 단계.");
                break;

            case GameState.MonsterTurn:
                Debug.Log($"[GameStateMachine] MonsterTurn 상태 진입. 몬스터 턴 시작 (턴 {turnCounter})");
                
                // 몬스터 턴 중에는 플레이어 UI 비활성화
                if (action1UI != null) action1UI.SetActive(false);
                if (action2UI != null) action2UI.SetActive(false);
                
                // MonsterTurnHandler를 통해 몬스터 턴 시작
                if (monsterTurnHandler != null)
                {
                    monsterTurnHandler.StartMonsterTurn();
                }
                else
                {
                    Debug.LogError("[GameStateMachine] MonsterTurnHandler가 할당되지 않았습니다! 몬스터 턴을 건너뜁니다.");
                    EndMonsterTurn();
                }
                break;

            case GameState.GameOver:
                Debug.Log("[GameStateMachine] GameOver 상태 진입. 게임 오버 UI 표시");
                
                // 모든 게임 UI 비활성화
                if (action1UI != null) action1UI.SetActive(false);
                if (action2UI != null) action2UI.SetActive(false);
                
                // 게임 오버 UI 표시
                if (gameOverUI != null)
                {
                    gameOverUI.SetActive(true);
                    // GameOverUI 컴포넌트가 있으면 Show() 메서드 호출
                    GameOverUI gameOverUIComponent = gameOverUI.GetComponent<GameOverUI>();
                    if (gameOverUIComponent != null)
                    {
                        gameOverUIComponent.Show();
                    }
                }
                else
                {
                    Debug.LogWarning("[GameStateMachine] gameOverUI가 할당되지 않았습니다!");
                }
                break;
        }
    }

    private void EndAction1AndStartAction2()
    {
        Debug.Log("[GameStateMachine] EndAction1AndStartAction2() 호출됨. Action2_Active로 전환");
        ChangeState(GameState.Action2_Active);
    }

    /// <summary>
    /// Action2 종료: 플레이어 턴 종료 후 몬스터 턴으로 이동
    /// </summary>
    public void EndAction2()
    {
        if (currentState != GameState.Action2_Active)
        {
            Debug.LogWarning($"EndAction2 호출 불가: 현재 상태가 Action2_Active가 아닙니다. (현재 상태: {currentState})");
            return;
        }

        Debug.Log($"행동2 종료. 플레이어 턴 종료 (턴 {turnCounter}).");

        // 버프 턴 업데이트 (remainingTurns 감소 및 만료 처리)
        if (PlayerStatManager.Instance != null)
        {
            PlayerStatManager.Instance.Buffs.EndTurn();
            Debug.Log("[GameStateMachine] 버프 턴 업데이트 완료");
        }

        // 몬스터 턴으로 전환
        ChangeState(GameState.MonsterTurn);
    }

    /// <summary>
    /// 몬스터 턴 종료: 다음 플레이어 턴으로 전환
    /// </summary>
    private void EndMonsterTurn()
    {
        if (currentState != GameState.MonsterTurn)
        {
            Debug.LogWarning($"[GameStateMachine] 몬스터 턴 종료 불가: 현재 상태가 MonsterTurn이 아닙니다. (현재 상태: {currentState})");
            return;
        }

        Debug.Log($"[GameStateMachine] 몬스터 턴 종료 (턴 {turnCounter})");

        // 턴 카운터 증가
        turnCounter++;
        NotifyTurnCounterChanged();

        Debug.Log($"[GameStateMachine] 플레이어 턴 시작 (턴 {turnCounter})");

        // UI 다시 활성화
        if (action1UI != null) action1UI.SetActive(true);
        if (action2UI != null) action2UI.SetActive(true);

        // 다음 플레이어 턴 시작 (SkillReset 상태로 전환)
        ChangeState(GameState.SkillReset);
    }

    /// <summary>
    /// 현재 턴 카운터 반환
    /// </summary>
    public int GetTurnCounter() => turnCounter;

    /// <summary>
    /// 턴 카운터 변경 이벤트 알림
    /// </summary>
    private void NotifyTurnCounterChanged()
    {
        OnTurnCounterChanged?.Invoke(turnCounter);
    }

    /// <summary>
    /// 턴 리셋 (게임 재시작 시 사용)
    /// </summary>
    public void ResetTurns()
    {
        turnCounter = 1;
        diceRolledThisTurn = false;
        NotifyTurnCounterChanged();
        Debug.Log("[GameStateMachine] 턴 리셋 완료");
    }

    /// <summary>
    /// 게임 전체 초기화 (재시작 시 사용)
    /// </summary>
    public void ResetGame()
    {
        Debug.Log("[GameStateMachine] 게임 전체 초기화 시작");
        
        // 턴 리셋
        ResetTurns();
        
        // 게임 상태를 SkillReset으로 초기화
        currentState = GameState.SkillReset;
        
        // 플레이어 버프 초기화
        if (PlayerStatManager.Instance != null)
        {
            // 버프 초기화 (필요시 BuffManager에 Clear 메서드 추가 필요)
            Debug.Log("[GameStateMachine] 플레이어 버프 초기화");
        }
        
        // GameData 초기화
        if (GameData.Instance != null)
        {
            GameData.Instance.diceValueFromAction1 = 0;
            Debug.Log("[GameStateMachine] GameData 초기화 완료");
        }
        
        // PlayerManager 코스트 초기화
        if (playerManager != null)
        {
            playerManager.ResetCost();
            Debug.Log("[GameStateMachine] PlayerManager 코스트 초기화 완료");
        }
        else if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.ResetCost();
            Debug.Log("[GameStateMachine] PlayerManager 코스트 초기화 완료 (Instance 사용)");
        }
        
        Debug.Log("[GameStateMachine] 게임 전체 초기화 완료");
    }

    /// <summary>
    /// 주사위 버튼 상태 업데이트 (SkillSelection 상태에서 호출)
    /// </summary>
    private void UpdateDiceButtonState()
    {
        // DiceButton 찾기
        DiceButton diceButton = FindObjectOfType<DiceButton>();
        if (diceButton != null)
        {
            Button buttonComponent = diceButton.GetComponent<Button>();
            if (buttonComponent != null)
            {
                // 주사위를 아직 사용하지 않았으면 활성화, 사용했으면 비활성화
                buttonComponent.interactable = !diceRolledThisTurn;
                Debug.Log($"[GameStateMachine] 주사위 버튼 상태 업데이트: {(buttonComponent.interactable ? "활성화" : "비활성화")}");
            }
        }
    }
}
