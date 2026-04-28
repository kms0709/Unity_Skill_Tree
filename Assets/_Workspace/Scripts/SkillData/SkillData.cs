using UnityEngine;

public class SkillData : ScriptableObject
{
    [Header("Information")]
    public Sprite IconSprite;
    public uint Index;
    public string Name;
    public string Description;

    [Header("Value")]
    public uint MaxLevel;
    public uint PrerequisiteSkill;
}
