using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// 게임 오버 UI: 플레이어 사망 시 표시되는 UI
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [Header("UI 컴포넌트")]
    [SerializeField] private GameObject gameOverPanel;  // 게임 오버 패널 (전체 UI)
    [SerializeField] private TMP_Text gameOverText;   // 게임 오버 메시지 텍스트
    [SerializeField] private Button restartButton;       // 재시작 버튼 (옵션)
    [SerializeField] private Button mainMenuButton;      // 메인 메뉴 버튼 (옵션)

    [Header("설정")]
    [SerializeField] private string gameOverMessage = "Game Over";
    [SerializeField] private bool hideOnStart = true;    // 시작 시 자동으로 숨기기

    private void Awake()
    {
        // 자동으로 컴포넌트 찾기
        if (!gameOverPanel) gameOverPanel = gameObject;
        if (!gameOverText) gameOverText = GetComponentInChildren<TMP_Text>(true);
        if (!restartButton) restartButton = GetComponentInChildren<Button>(true);
    }

    private void Start()
    {
        // 시작 시 숨기기
        if (hideOnStart)
        {
            Hide();
        }

        // 버튼 이벤트 연결
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
        }
    }

    /// <summary>
    /// 게임 오버 UI 표시
    /// </summary>
    public void Show()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // 게임 오버 메시지 설정
        if (gameOverText != null)
        {
            gameOverText.text = gameOverMessage;
        }

        Debug.Log("[GameOverUI] 게임 오버 UI 표시");
    }

    /// <summary>
    /// 게임 오버 UI 숨기기
    /// </summary>
    public void Hide()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Debug.Log("[GameOverUI] 게임 오버 UI 숨김");
    }

    /// <summary>
    /// 재시작 버튼 클릭 핸들러
    /// </summary>
    private void OnRestartButtonClicked()
    {
        Debug.Log("[GameOverUI] 재시작 버튼 클릭");
        
        // 게임 상태 초기화
        RestartGame();
    }

    /// <summary>
    /// 게임 재시작 (게임 상태 초기화 후 씬 다시 로드)
    /// </summary>
    public void RestartGame()
    {
        Debug.Log("[GameOverUI] 게임 재시작 시작");
        
        // GameStateMachine이 있으면 게임 상태 리셋
        if (GameStateMachine.Instance != null)
        {
            GameStateMachine.Instance.ResetGame();
        }
        
        // 플레이어 HP 회복
        if (PlayerStatManager.Instance != null)
        {
            PlayerStatManager.Instance.FullHeal();
            Debug.Log("[GameOverUI] 플레이어 HP 회복 완료");
        }
        
        // 현재 씬 다시 로드
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// 메인 메뉴 버튼 클릭 핸들러
    /// </summary>
    private void OnMainMenuButtonClicked()
    {
        Debug.Log("[GameOverUI] 메인 메뉴 버튼 클릭");
        
        // 메인 메뉴 씬으로 이동 (씬 이름은 프로젝트에 맞게 수정 필요)
        // UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// 게임 오버 메시지 설정
    /// </summary>
    public void SetGameOverMessage(string message)
    {
        gameOverMessage = message;
        if (gameOverText != null)
        {
            gameOverText.text = message;
        }
    }
}

