using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 버프 아이콘 UI: 현재 활성화된 버프들을 아이콘으로 표시합니다.
/// </summary>
public class BuffIconUI : MonoBehaviour
{
    [Header("UI 설정")]
    [SerializeField] private Transform buffIconParent;     // 버프 아이콘들이 배치될 부모 Transform
    [SerializeField] private GameObject buffIconPrefab;    // 버프 아이콘 프리팹 (Image + TMP_Text)

    [Header("레이아웃 설정")]
    [SerializeField] private float iconSpacing = 10f;       // 아이콘 간 간격
    [SerializeField] private int maxIconsPerRow = 5;       // 한 줄에 표시할 최대 아이콘 수

    private List<GameObject> activeBuffIcons = new List<GameObject>();

    private void Start()
    {
        // 부모 Transform 자동 찾기
        if (!buffIconParent)
        {
            buffIconParent = transform;
        }

        // 프리팹이 없으면 기본 프리팹 생성
        if (!buffIconPrefab)
        {
            CreateDefaultPrefab();
        }

        // 초기 버프 표시
        if (PlayerStatManager.Instance != null)
        {
            var activeBuffs = PlayerStatManager.Instance.Buffs.activeBuffs;
            RefreshBuffIcons(activeBuffs);
        }
    }

    private void Update()
    {
        // 버프가 변경되었는지 확인 (리스트 크기 변경 또는 턴 수 변경)
        if (PlayerStatManager.Instance != null)
        {
            var activeBuffs = PlayerStatManager.Instance.Buffs.activeBuffs;
            
            // 버프 개수 변경 확인
            if (activeBuffIcons.Count != activeBuffs.Count)
            {
                RefreshBuffIcons(activeBuffs);
            }
            else
            {
                // 턴 수만 업데이트
                UpdateExistingIcons(activeBuffs);
            }
        }
    }

    /// <summary>
    /// 기본 버프 아이콘 프리팹 생성
    /// </summary>
    private void CreateDefaultPrefab()
    {
        GameObject prefab = new GameObject("BuffIcon");
        RectTransform rectTransform = prefab.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(60f, 60f);

        Image image = prefab.AddComponent<Image>();
        image.color = Color.white;

        // 턴 수 표시용 텍스트
        GameObject textObj = new GameObject("TurnText");
        textObj.transform.SetParent(prefab.transform);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TMPro.TMP_Text text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.text = "";
        text.fontSize = 12f;
        text.alignment = TMPro.TextAlignmentOptions.BottomRight;
        text.color = Color.white;

        buffIconPrefab = prefab;
    }


    /// <summary>
    /// 버프 아이콘 새로고침
    /// </summary>
    private void RefreshBuffIcons(System.Collections.Generic.List<SkillCard> buffs)
    {
        // 기존 아이콘 제거
        foreach (var icon in activeBuffIcons)
        {
            if (icon != null)
            {
                Destroy(icon);
            }
        }
        activeBuffIcons.Clear();

        // 새 아이콘 생성
        for (int i = 0; i < buffs.Count; i++)
        {
            CreateBuffIcon(buffs[i], i);
        }
    }

    /// <summary>
    /// 기존 아이콘 업데이트 (턴 수만 변경)
    /// </summary>
    private void UpdateExistingIcons(System.Collections.Generic.List<SkillCard> buffs)
    {
        for (int i = 0; i < activeBuffIcons.Count && i < buffs.Count; i++)
        {
            if (activeBuffIcons[i] != null)
            {
                UpdateBuffIcon(activeBuffIcons[i], buffs[i]);
            }
        }
    }

    /// <summary>
    /// 버프 아이콘 생성
    /// </summary>
    private void CreateBuffIcon(SkillCard buff, int index)
    {
        GameObject iconObj = Instantiate(buffIconPrefab, buffIconParent);
        RectTransform rectTransform = iconObj.GetComponent<RectTransform>();

        // 레이아웃 설정
        int row = index / maxIconsPerRow;
        int col = index % maxIconsPerRow;
        float x = col * (rectTransform.sizeDelta.x + iconSpacing);
        float y = -row * (rectTransform.sizeDelta.y + iconSpacing);
        rectTransform.anchoredPosition = new Vector2(x, y);

        // 아이콘 설정
        UpdateBuffIcon(iconObj, buff);

        activeBuffIcons.Add(iconObj);
    }

    /// <summary>
    /// 버프 아이콘 업데이트
    /// </summary>
    private void UpdateBuffIcon(GameObject iconObj, SkillCard buff)
    {
        if (iconObj == null || buff == null) return;

        // 이미지 설정
        Image image = iconObj.GetComponent<Image>();
        if (image != null && buff.sp != null)
        {
            image.sprite = buff.sp;
            image.color = buff.cardColor;
        }

        // 턴 수 텍스트 설정
        TMPro.TMP_Text turnText = iconObj.GetComponentInChildren<TMPro.TMP_Text>();
        if (turnText != null)
        {
            if (buff.remainingTurns > 0)
            {
                turnText.text = buff.remainingTurns.ToString();
                turnText.gameObject.SetActive(true);
            }
            else
            {
                turnText.gameObject.SetActive(false);
            }
        }
    }
}

