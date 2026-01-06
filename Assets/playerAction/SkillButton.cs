using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class SkillButton : MonoBehaviour, IPointerClickHandler
{
    [Header("버튼 정보")]
    public int buttonIndex;  // SkillManager의 skillButtons 리스트에서의 인덱스

    [Header("UI (선택사항 - 버튼 자체 표시용)")]
    public Image skillIconImage;  // 이 버튼에 할당된 스킬 아이콘
    public Image buttonBackgroundImage;  // 버튼 배경색 변경용 (선택사항)
    public TMP_Text skillNameText;  // 이 버튼에 할당된 스킬 이름
    public TMP_Text skillCostText;  // 이 버튼에 할당된 스킬 코스트 (아이콘 밑에 작게 표시)

    // SkillManager가 할당한 스킬
    [HideInInspector]
    public SkillCard assignedSkill;

    void Awake()
    {
        // Awake에서 Image 찾기 시도 (Start보다 먼저 실행)
        FindImageComponents();
        // Awake에서 TMP_Text도 찾기 시도
        FindTextComponents();
    }

    void Start()
    {
        // Image 컴포넌트 자동 찾기 (Awake에서 찾지 못했으면 다시 시도)
        if (skillIconImage == null || buttonBackgroundImage == null)
        {
            FindImageComponents();
        }
        
        // TMP_Text 컴포넌트 자동 찾기
        FindTextComponents();
        
        // SkillManager에 자동 등록 (Awake 이후이므로 Start에서)
        if (SkillManager.Instance != null)
        {
            // 인덱스가 설정되지 않았으면 자동으로 추가
            if (buttonIndex < 0)
            {
                RegisterToSkillManager();
            }
        }
    }

    // Image 컴포넌트 찾기 (재사용 가능한 메서드)
    private void FindImageComponents()
    {
        // Image 컴포넌트 자동 찾기 (할당되지 않은 경우)
        if (skillIconImage == null)
        {
            // 현재 GameObject에서 Image 컴포넌트 찾기
            skillIconImage = GetComponent<Image>();
            
            if (skillIconImage != null)
            {
                Debug.Log($"[SkillButton {buttonIndex}] 현재 GameObject에서 Image 찾음: {skillIconImage.name}");
            }
            
            // 없으면 직접 자식 GameObject에서만 찾기 (재귀적으로 모든 자식을 찾지 않음)
            if (skillIconImage == null)
            {
                Debug.Log($"[SkillButton {buttonIndex}] 자식 GameObject 검색 시작... (자식 개수: {transform.childCount})");
                // 직접 자식만 검색
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform child = transform.GetChild(i);
                    Image img = child.GetComponent<Image>();
                    if (img != null)
                    {
                        skillIconImage = img;
                        Debug.Log($"[SkillButton {buttonIndex}] 자식 {i} ({child.name})에서 Image 찾음: {img.name}");
                        break;
                    }
                }
            }
            
            if (skillIconImage != null)
            {
                Debug.Log($"[SkillButton {buttonIndex}] Image 컴포넌트 자동 할당 완료: {skillIconImage.name} (GameObject: {skillIconImage.gameObject.name}, InstanceID: {skillIconImage.GetInstanceID()})");
            }
            else
            {
                Debug.LogWarning($"[SkillButton {buttonIndex}] Image 컴포넌트를 찾을 수 없습니다. GameObject: {gameObject.name}, 자식 개수: {transform.childCount}");
            }
        }
        
        // 배경 Image 컴포넌트 자동 찾기 (할당되지 않은 경우)
        if (buttonBackgroundImage == null)
        {
            // 현재 GameObject에서 Image 컴포넌트 찾기 (skillIconImage가 아닌 것)
            Image[] images = GetComponents<Image>();
            foreach (var img in images)
            {
                if (img != skillIconImage)
                {
                    buttonBackgroundImage = img;
                    break;
                }
            }
            
            // 없으면 직접 자식 GameObject에서 찾기
            if (buttonBackgroundImage == null)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform child = transform.GetChild(i);
                    Image img = child.GetComponent<Image>();
                    if (img != null && img != skillIconImage)
                    {
                        buttonBackgroundImage = img;
                        break;
                    }
                }
            }
            
            if (buttonBackgroundImage != null)
            {
                Debug.Log($"[SkillButton {buttonIndex}] 배경 Image 컴포넌트 자동 할당: {buttonBackgroundImage.name} (GameObject: {buttonBackgroundImage.gameObject.name}, InstanceID: {buttonBackgroundImage.GetInstanceID()})");
            }
        }
    }

    // TMP_Text 컴포넌트 찾기
    private void FindTextComponents()
    {
        // 스킬 이름 TMP_Text 컴포넌트 자동 찾기 (할당되지 않은 경우)
        if (skillNameText == null)
        {
            // 현재 GameObject에서 TMP_Text 컴포넌트 찾기
            skillNameText = GetComponent<TMP_Text>();
            
            if (skillNameText != null)
            {
                Debug.Log($"[SkillButton {buttonIndex}] 현재 GameObject에서 TMP_Text 찾음: {skillNameText.name}");
            }
            
            // 없으면 자식 GameObject에서 찾기
            if (skillNameText == null)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform child = transform.GetChild(i);
                    TMP_Text text = child.GetComponent<TMP_Text>();
                    if (text != null)
                    {
                        skillNameText = text;
                        Debug.Log($"[SkillButton {buttonIndex}] 자식 {i} ({child.name})에서 TMP_Text 찾음: {text.name}");
                        break;
                    }
                }
            }
            
            // GetComponentInChildren으로도 시도
            if (skillNameText == null)
            {
                TMP_Text[] allTexts = GetComponentsInChildren<TMP_Text>();
                if (allTexts.Length > 0)
                {
                    skillNameText = allTexts[0];
                    Debug.Log($"[SkillButton {buttonIndex}] GetComponentInChildren으로 TMP_Text 찾음: {skillNameText.name}");
                }
            }
            
            if (skillNameText != null)
            {
                Debug.Log($"[SkillButton {buttonIndex}] 스킬 이름 TMP_Text 컴포넌트 자동 할당 완료: {skillNameText.name}");
            }
            else
            {
                Debug.LogWarning($"[SkillButton {buttonIndex}] 스킬 이름 TMP_Text 컴포넌트를 찾을 수 없습니다.");
            }
        }

        // 코스트 TMP_Text 컴포넌트 자동 찾기 (할당되지 않은 경우)
        if (skillCostText == null)
        {
            // 모든 TMP_Text 컴포넌트 찾기
            TMP_Text[] allTexts = GetComponentsInChildren<TMP_Text>();
            
            // skillNameText가 아닌 다른 TMP_Text를 코스트 텍스트로 사용
            foreach (var text in allTexts)
            {
                if (text != skillNameText)
                {
                    skillCostText = text;
                    Debug.Log($"[SkillButton {buttonIndex}] 코스트 TMP_Text 자동 할당: {skillCostText.name}");
                    break;
                }
            }
            
            // 찾지 못했으면 경고 (선택사항이므로 경고만)
            if (skillCostText == null)
            {
                Debug.LogWarning($"[SkillButton {buttonIndex}] 코스트 TMP_Text를 찾을 수 없습니다. Unity 에디터에서 수동으로 할당하거나 자식 GameObject에 추가하세요.");
            }
        }
    }

    // SkillManager에 자동 등록
    private void RegisterToSkillManager()
    {
        if (SkillManager.Instance != null && !SkillManager.Instance.skillButtons.Contains(this))
        {
            SkillManager.Instance.skillButtons.Add(this);
            buttonIndex = SkillManager.Instance.skillButtons.Count - 1;
        }
    }

    // SkillManager가 호출하여 스킬 할당
    public void AssignSkill(SkillCard skill)
    {
        assignedSkill = skill;

        // 컴포넌트가 아직 찾아지지 않았을 수 있으므로 다시 시도
        if (skillNameText == null)
        {
            FindTextComponents();
        }
        if (skillIconImage == null || buttonBackgroundImage == null)
        {
            FindImageComponents();
        }

        // 디버깅: 스킬 할당 확인
        if (skill != null)
        {
            Debug.Log($"[SkillButton {buttonIndex}] 스킬 할당: {skill.targetStat}, 아이콘: {(skill.sp != null ? skill.sp.name : "null")}, 색상: {skill.cardColor}, 이름: {skill.skillName}");
        }

        // UI 업데이트
        if (skillIconImage != null)
        {
            if (skill != null && skill.sp != null)
            {
                skillIconImage.sprite = skill.sp;
                // Image 색상 설정: 아이콘에 색상 틴트 적용
                // Unity Image는 색상을 곱셈으로 적용하므로, 원하는 색상을 직접 설정
                skillIconImage.color = skill.cardColor;
                // Image가 보이도록 활성화
                skillIconImage.enabled = true;
                
                // Image 컴포넌트의 GameObject도 활성화 확인
                if (skillIconImage.gameObject != null)
                {
                    skillIconImage.gameObject.SetActive(true);
                }
                
                Debug.Log($"[SkillButton {buttonIndex}] 아이콘 설정 완료: {skill.sp.name}, 색상: {skill.cardColor}, Image 활성화: {skillIconImage.enabled}");
            }
            else if (skill != null)
            {
                // 스킬은 있지만 아이콘이 없는 경우
                skillIconImage.sprite = null;
                skillIconImage.color = skill.cardColor;
                skillIconImage.enabled = false;
                Debug.LogWarning($"[SkillButton {buttonIndex}] 스킬은 있지만 아이콘이 없습니다. SkillData의 icon 필드를 확인하세요.");
            }
            else
            {
                // 스킬이 없는 경우
                skillIconImage.sprite = null;
                skillIconImage.color = new Color(1, 1, 1, 0.3f);
                skillIconImage.enabled = false;
            }
        }
        else
        {
            Debug.LogWarning($"[SkillButton {buttonIndex}] skillIconImage가 할당되지 않았습니다. Unity 에디터에서 Image 컴포넌트를 할당하세요.");
        }

        // 버튼 배경색 업데이트 (선택사항)
        if (buttonBackgroundImage != null && skill != null)
        {
            buttonBackgroundImage.color = skill.cardColor;
            buttonBackgroundImage.enabled = true;
            if (buttonBackgroundImage.gameObject != null)
            {
                buttonBackgroundImage.gameObject.SetActive(true);
            }
            Debug.Log($"[SkillButton {buttonIndex}] 배경색 설정: {skill.cardColor}");
        }

        // 스킬 이름 텍스트 업데이트
        if (skillNameText != null)
        {
            if (skill != null)
            {
                // skillName이 있으면 사용, 없으면 targetStat 사용
                string displayName = !string.IsNullOrEmpty(skill.skillName) 
                    ? skill.skillName 
                    : skill.targetStat.ToString();
                skillNameText.text = displayName;
                skillNameText.enabled = true;
                if (skillNameText.gameObject != null)
                {
                    skillNameText.gameObject.SetActive(true);
                }
                Debug.Log($"[SkillButton {buttonIndex}] 스킬 이름 설정 완료: '{displayName}' (TMP_Text: {skillNameText.name}, GameObject: {skillNameText.gameObject.name})");
            }
            else
            {
                skillNameText.text = "";
                skillNameText.enabled = false;
            }
        }
        else
        {
            Debug.LogWarning($"[SkillButton {buttonIndex}] skillNameText가 null입니다! GameObject: {gameObject.name}, 자식 개수: {transform.childCount}");
            Debug.LogWarning($"[SkillButton {buttonIndex}] TMP_Text 컴포넌트를 찾을 수 없습니다. Unity 에디터에서 확인하세요:");
            Debug.LogWarning($"[SkillButton {buttonIndex}] 1. 버튼 GameObject에 TMP_Text 컴포넌트가 있는지");
            Debug.LogWarning($"[SkillButton {buttonIndex}] 2. 자식 GameObject 중 하나에 TMP_Text가 있는지");
            Debug.LogWarning($"[SkillButton {buttonIndex}] 3. Inspector에서 SkillButton의 'Skill Name Text' 필드에 수동으로 할당");
        }

        // 코스트 텍스트 업데이트 (아이콘 밑에 작게 표시)
        if (skillCostText != null)
        {
            if (skill != null)
            {
                skillCostText.text = skill.cost.ToString();
                skillCostText.enabled = true;
                if (skillCostText.gameObject != null)
                {
                    skillCostText.gameObject.SetActive(true);
                }
                Debug.Log($"[SkillButton {buttonIndex}] 코스트 설정 완료: {skill.cost} (TMP_Text: {skillCostText.name})");
            }
            else
            {
                skillCostText.text = "";
                skillCostText.enabled = false;
            }
        }
        else
        {
            Debug.LogWarning($"[SkillButton {buttonIndex}] skillCostText가 null입니다. 코스트가 표시되지 않을 수 있습니다.");
        }
    }

    // Unity UI 이벤트 시스템을 통한 클릭 처리
    public void OnPointerClick(PointerEventData eventData)
    {
        // SkillManager에 클릭 이벤트 전달
        if (SkillManager.Instance != null)
        {
            // 인덱스가 유효한지 확인
            if (buttonIndex < 0 || buttonIndex >= SkillManager.Instance.skillButtons.Count)
            {
                Debug.LogWarning($"SkillButton: buttonIndex {buttonIndex}가 유효하지 않습니다. SkillManager에 등록되지 않았을 수 있습니다.");
                return;
            }

            SkillManager.Instance.OnSkillButtonClicked(buttonIndex);
        }
        else
        {
            Debug.LogError("SkillManager 인스턴스를 찾을 수 없습니다.");
        }
    }

    // Button 컴포넌트의 OnClick 이벤트에서도 사용 가능하도록 public 메서드 제공
    public void OnButtonClicked()
    {
        OnPointerClick(null);
    }
}
