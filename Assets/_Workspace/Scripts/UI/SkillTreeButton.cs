using System;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeButton : MonoBehaviour
{
    [SerializeField] private SkillData _skillData;
    public event Action<SkillData> OnButtonClicked;

    public SkillData SkillData
    {
        get { return _skillData; }
        set { _skillData = value; }
    }

    public void InitButton()
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(96, 96) * 2f;

        if (_skillData != null)
        {
            GetComponent<Image>().sprite = _skillData.IconSprite;
        }
    }

    public void UIInteraction()
    {
        OnButtonClicked?.Invoke(_skillData);
    }

    private void Start()
    {
        if (_skillData != null)
        {
            GetComponent<Button>().onClick.AddListener(UIInteraction);
        }
    }
}
