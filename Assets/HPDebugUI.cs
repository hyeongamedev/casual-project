using UnityEngine;

/// <summary>
/// 플레이어와 몬스터의 현재 HP를 화면에 표시하는 디버그 UI
/// </summary>
public class HPDebugUI : MonoBehaviour
{
    [Header("디버그 표시 설정")]
    [SerializeField] private bool showDebugUI = true;
    [SerializeField] private int fontSize = 24;
    [SerializeField] private Color playerTextColor = Color.green;
    [SerializeField] private Color enemyTextColor = Color.red;
    [SerializeField] private Vector2 playerHPPosition = new Vector2(10, 10);
    [SerializeField] private Vector2 enemyHPPosition = new Vector2(10, 50);

    private GUIStyle labelStyle;
    private GUIStyle playerStyle;
    private GUIStyle enemyStyle;

    void Awake()
    {
        // GUIStyle 초기화
        labelStyle = new GUIStyle();
        labelStyle.fontSize = fontSize;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.normal.textColor = Color.white;

        playerStyle = new GUIStyle(labelStyle);
        playerStyle.normal.textColor = playerTextColor;

        enemyStyle = new GUIStyle(labelStyle);
        enemyStyle.normal.textColor = enemyTextColor;
    }

    void OnGUI()
    {
        if (!showDebugUI) return;

        // 플레이어 HP 표시
        if (PlayerStatManager.Instance != null)
        {
            float currentHP = PlayerStatManager.Instance.CurrentHP;
            float maxHP = PlayerStatManager.Instance.GetMaxHP();
            float hpPercent = maxHP > 0 ? (currentHP / maxHP) * 100f : 0f;
            
            string playerText = $"플레이어 HP: {currentHP:F1} / {maxHP:F1} ({hpPercent:F1}%)";
            GUI.Label(new Rect(playerHPPosition.x, playerHPPosition.y, 400, 30), playerText, playerStyle);
        }
        else
        {
            GUI.Label(new Rect(playerHPPosition.x, playerHPPosition.y, 400, 30), "플레이어 HP: PlayerStatManager 없음", playerStyle);
        }

        // 몬스터 HP 표시
        if (EnemyStatManager.Instance != null)
        {
            float currentHP = EnemyStatManager.Instance.CurrentHP;
            float maxHP = EnemyStatManager.Instance.GetMaxHP(EnemyStatManager.Instance.CurrentStage);
            float hpPercent = maxHP > 0 ? (currentHP / maxHP) * 100f : 0f;
            float attack = EnemyStatManager.Instance.GetAttack();
            float defense = EnemyStatManager.Instance.GetDefense();
            
            string enemyText = $"몬스터 HP: {currentHP:F1} / {maxHP:F1} ({hpPercent:F1}%) | 공격: {attack:F1} | 방어: {defense:F1}";
            GUI.Label(new Rect(enemyHPPosition.x, enemyHPPosition.y, 500, 30), enemyText, enemyStyle);
        }
        else
        {
            GUI.Label(new Rect(enemyHPPosition.x, enemyHPPosition.y, 400, 30), "몬스터 HP: EnemyStatManager 없음", enemyStyle);
        }

        // 추가 정보 표시 (선택사항)
        if (PlayerStatManager.Instance != null)
        {
            float playerAttack = PlayerStatManager.Instance.GetAttack();
            float playerDefense = PlayerStatManager.Instance.GetDefense();
            string playerStats = $"플레이어 공격: {playerAttack:F1} | 방어: {playerDefense:F1}";
            GUI.Label(new Rect(playerHPPosition.x, playerHPPosition.y + 30, 400, 30), playerStats, playerStyle);
        }
    }

    /// <summary>
    /// 디버그 UI 표시/숨김 토글
    /// </summary>
    public void ToggleDebugUI()
    {
        showDebugUI = !showDebugUI;
    }

    /// <summary>
    /// 디버그 UI 표시 설정
    /// </summary>
    public void SetShowDebugUI(bool show)
    {
        showDebugUI = show;
    }
}

