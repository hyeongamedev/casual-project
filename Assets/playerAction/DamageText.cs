using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// 데미지 텍스트: 공격 시 데미지 숫자를 표시하는 플로팅 텍스트
/// </summary>
public class DamageText : MonoBehaviour
{
    [Header("설정")]
    [SerializeField] private float floatSpeed = 100f;      // 위로 올라가는 속도
    [SerializeField] private float lifetime = 1f;          // 표시 시간
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);  // 페이드 아웃 커브
    [SerializeField] private Color damageColor = Color.red;    // 데미지 색상
    [SerializeField] private Color healColor = Color.green;    // 회복 색상

    private TMP_Text textComponent;
    private RectTransform rectTransform;
    private Vector2 startPosition;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
        if (!textComponent)
        {
            textComponent = GetComponentInChildren<TMP_Text>();
        }
        
        rectTransform = GetComponent<RectTransform>();
        if (!rectTransform)
        {
            rectTransform = GetComponentInParent<RectTransform>();
        }
    }

    /// <summary>
    /// 데미지 텍스트 표시
    /// </summary>
    public void ShowDamage(float damage, Vector2 uiPosition, bool isHeal = false)
    {
        Debug.Log($"[DamageText] ShowDamage 호출: damage={damage}, uiPosition={uiPosition}, isHeal={isHeal}");
        
        if (textComponent == null)
        {
            Debug.LogError("[DamageText] TMP_Text 컴포넌트를 찾을 수 없습니다!");
            return;
        }

        // 텍스트 설정
        textComponent.text = isHeal ? $"+{Mathf.CeilToInt(damage)}" : $"-{Mathf.CeilToInt(damage)}";
        textComponent.color = isHeal ? healColor : damageColor;
        Debug.Log($"[DamageText] 텍스트 설정: {textComponent.text}, 색상: {textComponent.color}");

        // 위치 설정 (UI 좌표계 사용)
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = uiPosition;
            startPosition = rectTransform.anchoredPosition;
            Debug.Log($"[DamageText] 위치 설정: {rectTransform.anchoredPosition}");
        }
        else
        {
            Debug.LogError("[DamageText] RectTransform을 찾을 수 없습니다!");
            return;
        }

        // 애니메이션 시작
        StartCoroutine(FloatAndFade());
        Debug.Log("[DamageText] 애니메이션 시작");
    }

    /// <summary>
    /// 위로 떠오르며 페이드 아웃하는 애니메이션
    /// </summary>
    private IEnumerator FloatAndFade()
    {
        float elapsed = 0f;
        Vector2 startPos = rectTransform != null ? rectTransform.anchoredPosition : Vector2.zero;

        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;

            // 위치 이동 (위로)
            if (rectTransform != null)
            {
                Vector2 newPos = startPos + new Vector2(0f, floatSpeed * elapsed);
                rectTransform.anchoredPosition = newPos;
            }

            // 페이드 아웃
            if (textComponent != null)
            {
                Color color = textComponent.color;
                color.a = fadeCurve.Evaluate(t);
                textComponent.color = color;
            }

            yield return null;
        }

        // 애니메이션 종료 후 파괴
        Destroy(gameObject);
    }
}

