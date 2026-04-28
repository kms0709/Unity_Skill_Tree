using System;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeButton : MonoBehaviour
{
    [SerializeField] private SkillData _skillData;
    public event Action<SkillData> OnShowUI;

    public SkillData SkillData
    {
        set
        {
            _skillData = value;
        }
    }

    public void InitButton()
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(96, 96);

        if (_skillData != null)
        {
            GetComponent<Image>().sprite = _skillData.IconSprite;
            GetComponent<Button>().onClick.AddListener(ShowUI);
        }
    }

    public void ShowUI()
    {
        OnShowUI?.Invoke(_skillData);
    }
}
