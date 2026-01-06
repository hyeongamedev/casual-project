
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro;

public class BuildCombinedText : MonoBehaviour
{
    [Header("SkillData")]

    [SerializeField] private SkillData source;          // ���� ���ø�
    [SerializeField] private SkillData[] sources;       // ���Ժ� ���ø�(����)

    [Header("Spawn Settings")]
    [SerializeField] private TextMeshProUGUI textPrefab;   // ���� �ؽ�Ʈ ������(TMP_Text)
    [SerializeField] private RectTransform spawnParent;    // ������ �θ�(�г�/ĵ���� ��)
    [SerializeField] private int spawnCount = 3;           // ������ �ؽ�Ʈ ����(3��)
    [SerializeField] private bool startHidden = true;   // ���� �� �����

    [Header("When a text is clicked (optional)")]
    public UnityEvent<string> onSkillChosen;               // Ŭ���� ��ų ���ڿ� �ݹ�

    private SkillCard[] insts = new SkillCard[4];        // inst1~4 ����
    private readonly List<GameObject> spawned = new();     // �����ص� �ؽ�Ʈ��


    void Start()
    {
        if (startHidden && spawnParent) spawnParent.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            GenerateMany(Mathf.Max(spawnCount, 1)); // insts ä���
            SpawnTexts();                             // �ؽ�Ʈ ���� & ���� ä���
        }
    }

    // --- �ؽ�Ʈ�� ���� ���� ---

    void SpawnTexts()
    {
        if (!textPrefab || !spawnParent)
        {

            Debug.LogWarning("BuffPreviewUI: textPrefab �Ǵ� spawnParent�� ������ϴ�.");
            return;
        }

 
        foreach (var go in spawned) if (go) Destroy(go);
        spawned.Clear();

        spawnParent.gameObject.SetActive(true);

        for (int i = 0; i < spawnCount; i++)
        {

            int idx = i; // insts[idx]�� ǥ��
            var t = Instantiate(textPrefab, spawnParent);
            t.raycastTarget = true;                   // Ŭ�� �ޱ�
            t.text = GetCombinedText(idx);         // �� �� ����

            // Ŭ�� �ڵ鷯 ���̱�

            var item = t.gameObject.AddComponent<BuffTextItem>();
            item.Init(this, idx);

            spawned.Add(t.gameObject);
        }
    }


    // --- �ؽ�Ʈ Ŭ�� ��: ���� ��ȯ + �ؽ�Ʈ ���� ---
    public void OnItemClicked(GameObject item, int index)
    {
        string info = GetCombinedText(index); // "Stat / Kind / +�� / nT"
        onSkillChosen?.Invoke(info);            // �ʿ��ϸ� �ν����Ϳ��� �̺�Ʈ�� �ޱ�

        Debug.Log($"[Selected] {info}");
        if (item) Destroy(item);
    }


    string FormatBuff(SkillCard b)
    {
        if (b == null) return "";
        string valueStr = (b.modKind == ModKind.Add)
            ? $"+{b.value}"
            : $"+{(b.value <= 1f ? b.value * 100f : b.value)}%";
        return $"{b.targetStat} / {b.modKind} / {valueStr} / {b.remainingTurns}T";
    }

    string GetCombinedText(params int[] indices)
    {
        if (indices == null || indices.Length == 0)

            indices = new int[] { 0, 1, 2, 3 }; // �⺻: ����


        var parts = new List<string>();
        foreach (var idx in indices)
        {
            if (idx < 0 || idx >= insts.Length) continue;
            var b = insts[idx];
            if (b == null) continue;
            parts.Add($"{idx + 1}) {FormatBuff(b)}");
        }
        return string.Join("\n", parts);
    }

    void GenerateMany(int n)
    {
        if (insts == null || insts.Length < 4) insts = new SkillCard[4];
        for (int i = 0; i < n && i < insts.Length; i++)
        {
            var src = (sources != null && i < sources.Length && sources[i] != null)
                        ? sources[i]
                        : source;
            insts[i] = src ? src.CreateInstance() : null;
        }
    }
}

