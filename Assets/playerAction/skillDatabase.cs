using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillDatabase", menuName = "Game/Skill Database")]
public class SkillDatabase : ScriptableObject
{
    [Tooltip("여기에 SkillData 에셋들을 드래그&드롭 하세요.")]
    public List<SkillData> entries = new List<SkillData>();

    public int Count => entries?.Count ?? 0;

    public SkillData GetById(int id)
    {
        if (entries == null) return null;
        return entries.Find(b => b != null && b.id == id);
    }

    public SkillData GetRandomData()
    {
        if (entries == null || entries.Count == 0) return null;
        return entries[Random.Range(0, entries.Count)];
    }

    /// <summary>
    /// 무작위 SkillData를 하나 골라 즉시 SkillCard 인스턴스를 만들어 반환.
    /// </summary>
    public SkillCard CreateRandomInstance()
    {
        var data = GetRandomData();
        return data ? data.CreateInstance() : null;
    }
}