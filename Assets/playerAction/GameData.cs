using UnityEngine;

/// <summary>
/// Action1에서 Action2로 전달되는 데이터를 저장하는 Singleton 클래스
/// 주사위 굴리기 결과(코스트)를 저장하고, Action2에서 사용할 수 있도록 합니다.
/// </summary>
public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Action1에서 Action2로 전달되는 데이터")]
    [Tooltip("Action1에서 굴린 주사위 결과값 (코스트)")]
    public int diceValueFromAction1 = 0;

    void Awake()
    {
        Debug.Log($"[GameData] Awake() 호출됨. GameObject: {gameObject.name}, Instance: {(Instance != null ? (Instance.gameObject != null ? Instance.gameObject.name : "destroyed") : "null")}");

        // Unity 에디터에서 Play 모드를 중지했다가 다시 시작할 때, 
        // DontDestroyOnLoad 객체가 파괴되지 않고 남아있을 수 있음
        // 이 경우 Instance는 null이 아니지만 실제 GameObject는 파괴되었을 수 있음
        if (Instance != null && Instance.gameObject == null)
        {
            Debug.LogWarning("[GameData] 기존 Instance의 GameObject가 파괴되었습니다. Instance를 null로 초기화합니다.");
            Instance = null;
        }

        // 중복 인스턴스 체크를 먼저 수행
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[GameData] 중복 인스턴스 감지! 기존 인스턴스 유지. (새 인스턴스: {gameObject.name}, 기존 인스턴스: {Instance.gameObject.name})");
            Debug.LogWarning($"[GameData] 새 인스턴스의 GameObject를 파괴합니다. (씬: {gameObject.scene.name})");
            // GameObject 전체를 파괴 (GameData는 단독 GameObject이므로)
            Destroy(gameObject);
            return;
        }

        // 인스턴스 설정
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"[GameData] GameData 인스턴스 초기화 완료 (GameObject: {gameObject.name}, 씬: {gameObject.scene.name})");
        }
        else
        {
            Debug.Log($"[GameData] 이미 인스턴스가 설정되어 있습니다. (현재: {gameObject.name})");
        }
    }

    /// <summary>
    /// 주사위 값을 초기화합니다 (새 턴 시작 시 호출)
    /// </summary>
    public void ResetDiceValue()
    {
        diceValueFromAction1 = 0;
        Debug.Log("[GameData] 주사위 값 초기화");
    }

    void OnDestroy()
    {
        // 씬 전환 시 Instance를 null로 설정
        if (Instance == this)
        {
            Instance = null;
            Debug.Log("[GameData] GameData 인스턴스 해제");
        }
    }
}

