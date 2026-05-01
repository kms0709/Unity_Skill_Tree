using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PlayerData
{
    private List<uint> _currentLevel;

    /// <summary>
    /// 데이터 초기화
    /// </summary>
    /// <param name="size">스킬 개수</param>
    public PlayerData(int size)
    {
        _currentLevel = Enumerable.Repeat(0u, size).ToList();
    }
    
    /// <summary>
    /// 현재 레벨 불러오기
    /// </summary>
    /// <param name="index">스킬 번호</param>
    /// <returns>해당 번호의 레벨</returns>
    public uint GetLevel(uint index)
    {
        return _currentLevel[(int)index - 1];
    }

    /// <summary>
    /// 레벨 설정
    /// </summary>
    /// <param name="index">스킬 번호</param>
    /// <param name="value">설정할 레벨</param>
    public void SetLevel(uint index, uint value)
    {
        _currentLevel[(int)index - 1] = value;
    }
}

public class SkillTreeUILogic : MonoBehaviour
{
    private Dictionary<uint, SkillTreeButton> _buttons = new Dictionary<uint, SkillTreeButton>();
    private PlayerData _playerData;
    [SerializeField] private SkillInformationUI _skillInfoUI;

    private void Awake()
    {
        // 자식 버튼 가지고 있기
        SkillTreeButton[] buttons = GetComponentsInChildren<SkillTreeButton>();
        foreach (SkillTreeButton button in buttons)
        {
            // 선행 스킬이 필요한 스킬은 상호작용 끄기
            if (button.SkillData.Required != 0)
                button.GetComponent<Button>().interactable = false;

            button.OnButtonClicked += ShowUI;

            _buttons.Add(button.SkillData.Index, button);
        }

        _playerData = new PlayerData(buttons.Length);
    }

    /// <summary>
    /// 버튼을 누르면 UI 보여주기
    /// </summary>
    /// <param name="data"></param>
    public void ShowUI(SkillData data)
    {
        Vector3 offset = new Vector2(600f, -200f);
        _skillInfoUI.transform.position = _buttons[data.Index].transform.position + offset;

        if (_skillInfoUI.IsOpen)
            SkillLvUp(data);
        _skillInfoUI.Open(data, _playerData);
    }

    /// <summary>
    /// 스킬 레벨 올리기
    /// </summary>
    /// <param name="data"></param>
    public void SkillLvUp(SkillData data)
    {
        uint currentLevel = _playerData.GetLevel(data.Index);
        if (currentLevel < data.MaxLevel)
        _playerData.SetLevel(data.Index, currentLevel + 1);

        for (uint i = 1; i <= _buttons.Count; i++)
        {
            if (data.Index == _buttons[i].SkillData.Required)
            {
                _buttons[i].GetComponent<Button>().interactable = true;
                break;
            }
        }

    }
}
