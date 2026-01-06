using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SkillData))]
[CanEditMultipleObjects]
public class SkillDataEditor : Editor
{
    private SerializedProperty iconProperty;
    private SerializedProperty buffColorProperty;
    private SerializedProperty skillNameProperty;
    private SerializedProperty descriptionProperty;
    private SerializedProperty cardTypeProperty;
    private SerializedProperty targetStatProperty;
    private SerializedProperty modKindProperty;

    private void OnEnable()
    {
        iconProperty = serializedObject.FindProperty("icon");
        buffColorProperty = serializedObject.FindProperty("buffColor");
        skillNameProperty = serializedObject.FindProperty("skillName");
        descriptionProperty = serializedObject.FindProperty("description");
        cardTypeProperty = serializedObject.FindProperty("cardType");
        targetStatProperty = serializedObject.FindProperty("targetStat");
        modKindProperty = serializedObject.FindProperty("modKind");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SkillData skillData = (SkillData)target;

        // 제목 스타일
        GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
        titleStyle.fontSize = 14;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("스킬 미리보기", titleStyle);
        EditorGUILayout.Space(5);

        // 아이콘과 색상 미리보기 영역
        EditorGUILayout.BeginVertical("box");
        
        // 아이콘 미리보기
        if (iconProperty.objectReferenceValue != null)
        {
            Sprite icon = iconProperty.objectReferenceValue as Sprite;
            if (icon != null && icon.texture != null)
            {
                Rect iconRect = GUILayoutUtility.GetRect(100, 100, GUILayout.Width(100), GUILayout.Height(100));
                
                // Sprite의 텍스처 영역 계산
                Rect spriteRect = icon.rect;
                Rect uvRect = new Rect(
                    spriteRect.x / icon.texture.width,
                    spriteRect.y / icon.texture.height,
                    spriteRect.width / icon.texture.width,
                    spriteRect.height / icon.texture.height
                );
                
                // 텍스처 그리기
                GUI.DrawTextureWithTexCoords(iconRect, icon.texture, uvRect);
            }
            else
            {
                EditorGUILayout.HelpBox("아이콘 Sprite가 유효하지 않습니다.", MessageType.Warning);
            }
        }
        else
        {
            EditorGUILayout.HelpBox("아이콘이 설정되지 않았습니다.", MessageType.Warning);
        }

        EditorGUILayout.Space(5);

        // 색상 미리보기
        Color previewColor = buffColorProperty.colorValue;
        if (previewColor.a == 0)
        {
            previewColor = Color.white; // 투명하면 흰색으로 표시
        }

        Rect colorRect = GUILayoutUtility.GetRect(0, 30, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(colorRect, previewColor);
        
        // 색상 정보 텍스트
        GUIStyle colorTextStyle = new GUIStyle(EditorStyles.label);
        colorTextStyle.normal.textColor = GetContrastColor(previewColor);
        colorTextStyle.alignment = TextAnchor.MiddleCenter;
        EditorGUI.LabelField(colorRect, $"색상: R:{previewColor.r:F2} G:{previewColor.g:F2} B:{previewColor.b:F2}", colorTextStyle);

        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(10);

        // 기본 정보
        EditorGUILayout.LabelField("기본 정보", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(skillNameProperty, new GUIContent("스킬 이름"));
        EditorGUILayout.PropertyField(descriptionProperty, new GUIContent("설명"));

        EditorGUILayout.Space(5);

        // 카드 타입
        EditorGUILayout.LabelField("카드 타입", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(cardTypeProperty, new GUIContent("타입"));

        EditorGUILayout.Space(5);

        // 효과 대상
        EditorGUILayout.LabelField("효과 대상", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(targetStatProperty, new GUIContent("대상 스탯"));
        EditorGUILayout.PropertyField(modKindProperty, new GUIContent("수정 종류"));

        EditorGUILayout.Space(5);

        // 효과 범위
        EditorGUILayout.LabelField("효과 범위", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("minDuration"), new GUIContent("지속턴 최소값"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("maxDuration"), new GUIContent("지속턴 최대값"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("minEffect"), new GUIContent("효과 최소값"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("maxEffect"), new GUIContent("효과 최대값"));

        EditorGUILayout.Space(5);

        // 코스트
        EditorGUILayout.LabelField("코스트", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("minCost"), new GUIContent("코스트 최소값"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("maxCost"), new GUIContent("코스트 최대값"));

        EditorGUILayout.Space(5);

        // 연출
        EditorGUILayout.LabelField("연출", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(iconProperty, new GUIContent("아이콘 이미지"));
        EditorGUILayout.PropertyField(buffColorProperty, new GUIContent("UI 강조색"));

        // 미리보기 버튼
        EditorGUILayout.Space(10);
        if (GUILayout.Button("스킬 카드 미리보기 생성", GUILayout.Height(30)))
        {
            SkillCard previewCard = skillData.CreateInstance();
            if (previewCard != null)
            {
                string info = $"타입: {previewCard.cardType}\n" +
                             $"스탯: {previewCard.targetStat}\n" +
                             $"효과: {previewCard.modKind} {previewCard.value}\n" +
                             $"지속턴: {previewCard.remainingTurns}\n" +
                             $"코스트: {previewCard.cost}";
                EditorUtility.DisplayDialog("스킬 카드 미리보기", info, "확인");
            }
        }

        serializedObject.ApplyModifiedProperties();
    }

    // 대비되는 색상 반환 (텍스트 가독성을 위해)
    private Color GetContrastColor(Color backgroundColor)
    {
        float brightness = (backgroundColor.r * 0.299f + backgroundColor.g * 0.587f + backgroundColor.b * 0.114f);
        return brightness > 0.5f ? Color.black : Color.white;
    }
}

