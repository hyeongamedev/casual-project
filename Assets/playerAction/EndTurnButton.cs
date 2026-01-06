using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 턴 종료 버튼: Action2에서 플레이어 턴을 종료하고 다음 턴으로 이동합니다.
/// </summary>
public class EndTurnButton : MonoBehaviour, IPointerClickHandler
{
    private Button buttonComponent;

    void Start()
    {
        // Button 컴포넌트가 있으면 OnClick 이벤트에 연결
        buttonComponent = GetComponent<Button>();
        if (buttonComponent != null)
        {
            buttonComponent.onClick.AddListener(OnButtonClicked);
            Debug.Log("[EndTurnButton] Button 컴포넌트 발견 및 OnClick 이벤트 연결 완료");
        }
        else
        {
            Debug.Log("[EndTurnButton] Button 컴포넌트 없음. IPointerClickHandler만 사용합니다.");
        }
    }

    // Unity UI 이벤트 시스템을 통한 클릭 처리
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"[EndTurnButton] OnPointerClick 호출됨");
        EndTurn();
    }

    // Button 컴포넌트의 OnClick 이벤트에서도 사용 가능하도록 public 메서드 제공
    public void OnButtonClicked()
    {
        Debug.Log($"[EndTurnButton] OnButtonClicked 호출됨");
        EndTurn();
    }

    private void EndTurn()
    {
        Debug.Log($"[EndTurnButton] EndTurn() 메서드 호출 시작");

        // Instance가 null이면 FindObjectOfType으로 찾기 시도
        if (GameStateMachine.Instance == null)
        {
            Debug.LogWarning("[EndTurnButton] GameStateMachine.Instance가 null입니다. FindObjectOfType으로 찾기 시도...");
            GameStateMachine found = FindObjectOfType<GameStateMachine>();
            if (found == null)
            {
                Debug.LogError("[EndTurnButton] 씬에 GameStateMachine이 없습니다! 씬에 GameStateMachine 컴포넌트가 있는 GameObject가 있는지 확인하세요.");
                return;
            }
        }

        // 현재 상태 확인 (Action2_Active 상태일 때만 턴 종료 가능)
        GameStateMachine.GameState currentState = GameStateMachine.Instance.GetState();
        Debug.Log($"[EndTurnButton] 현재 게임 상태: {currentState}");

        if (currentState != GameStateMachine.GameState.Action2_Active)
        {
            Debug.LogWarning($"[EndTurnButton] 턴 종료 불가: 현재 상태가 Action2_Active가 아닙니다. (현재 상태: {currentState})");
            return;
        }

        Debug.Log("[EndTurnButton] 플레이어 턴 종료 시작");
        GameStateMachine.Instance.EndAction2();
        Debug.Log("[EndTurnButton] EndAction2() 호출 완료");
    }

    void OnDestroy()
    {
        // Button 컴포넌트의 이벤트 정리
        if (buttonComponent != null)
        {
            buttonComponent.onClick.RemoveListener(OnButtonClicked);
        }
    }
}

