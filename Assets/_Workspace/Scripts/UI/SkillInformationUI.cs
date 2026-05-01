using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SkillInformationUI : MonoBehaviour
{
    // 위치 값
    private RectTransform _rectTransform;

    // 자식 오브젝트
    [SerializeField] public Image Icon;
    [SerializeField] public TextMeshProUGUI NameText;
    [SerializeField] public TextMeshProUGUI LevelText;
    [SerializeField] public TextMeshProUGUI TypeText;
    [SerializeField] public TextMeshProUGUI DescriptionText;

    /// <summary>
    /// UI가 열렸는지 확인
    /// </summary>
    public bool IsOpen { get; private set; }

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    public void Open(SkillData data, PlayerData player)
    {
        IsOpen = true;

        // 아이콘 이미지 설정
        Icon.sprite = data.IconSprite;

        // 이름 설정
        NameText.text = data.Name;

        // 레벨 설정
        // 현재 레벨 / 최대 레벨
        LevelText.text = $"{player.GetLevel(data.Index)} / {data.MaxLevel}";

        // 패시브 / 액티브 타입 설정
        TypeText.text = (data.IsPassive) ? "Passive" : "Active";

        // 설명 설정
        DescriptionText.text = data.Description;
    }

    public void Close()
    {
        IsOpen = false;
        _rectTransform.anchoredPosition = new Vector2(2000f, 1000f);
    }
}
