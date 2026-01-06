using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// 주사위 버튼: SkillSelection 상태에서 주사위를 굴립니다.
/// </summary>
public class DiceButton : MonoBehaviour, IPointerClickHandler
{
    private Button buttonComponent;

    void Start()
    {
        // Button 컴포넌트가 있으면 OnClick 이벤트에 연결
        buttonComponent = GetComponent<Button>();
        if (buttonComponent != null)
        {
            buttonComponent.onClick.AddListener(OnButtonClicked);
            Debug.Log("[DiceButton] Button 컴포넌트 발견 및 OnClick 이벤트 연결 완료");
        }
        else
        {
            Debug.Log("[DiceButton] Button 컴포넌트 없음. IPointerClickHandler만 사용합니다.");
        }
    }

    // Unity UI 이벤트 시스템을 통한 클릭 처리
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("[DiceButton] OnPointerClick 호출됨");
        RollDice();
    }

    // Button 컴포넌트의 OnClick 이벤트에서도 사용 가능하도록 public 메서드 제공
    public void OnButtonClicked()
    {
        Debug.Log("[DiceButton] OnButtonClicked 호출됨");
        RollDice();
    }

    private void RollDice()
    {
        Debug.Log("[DiceButton] RollDice() 메서드 호출 시작");

        // Instance가 null이면 FindObjectOfType으로 찾기 시도
        if (GameStateMachine.Instance == null)
        {
            Debug.LogWarning("[DiceButton] GameStateMachine.Instance가 null입니다. FindObjectOfType으로 찾기 시도...");
            GameStateMachine found = FindObjectOfType<GameStateMachine>();
            if (found != null)
            {
                Debug.Log($"[DiceButton] GameStateMachine을 찾았습니다: {found.gameObject.name}");
            }
            else
            {
                Debug.LogError("[DiceButton] 씬에 GameStateMachine이 없습니다! 씬에 GameStateMachine 컴포넌트가 있는 GameObject가 있는지 확인하세요.");
                return;
            }
        }

        GameStateMachine.GameState currentState = GameStateMachine.Instance.GetState();
        Debug.Log($"[DiceButton] 현재 게임 상태: {currentState}");

        if (currentState != GameStateMachine.GameState.SkillSelection)
        {
            Debug.LogWarning($"[DiceButton] 주사위 굴리기 불가: 현재 상태가 SkillSelection이 아닙니다. (현재 상태: {currentState})");
            // 주사위 버튼 비활성화
            if (buttonComponent != null)
            {
                buttonComponent.interactable = false;
            }
            return;
        }

        Debug.Log("[DiceButton] 주사위 굴리기 시작");
        GameStateMachine.Instance.OnDiceButtonPushed();
        Debug.Log("[DiceButton] OnDiceButtonPushed() 호출 완료");
        
        // 주사위 사용 후 버튼 비활성화 (한 번만 사용 가능)
        if (buttonComponent != null)
        {
            buttonComponent.interactable = false;
            Debug.Log("[DiceButton] 주사위 버튼 비활성화 (한 번만 사용 가능)");
        }
    }

    void OnDestroy()
    {
        if (buttonComponent != null)
        {
            buttonComponent.onClick.RemoveListener(OnButtonClicked);
        }
    }
}

