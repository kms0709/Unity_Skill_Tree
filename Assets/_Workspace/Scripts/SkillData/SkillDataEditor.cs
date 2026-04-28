using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class SkillDataEditor : EditorWindow
{
    //=====================================================
    // * 메뉴 버튼 *
    //=====================================================

    /// <summary>
    /// Custom Editor를 호출하는 메뉴를 생성합니다.
    /// </summary>
    [MenuItem("Custom/Skill Editor")]
    public static void ShowEditor()
    {
        GetWindow<SkillDataEditor>("Skill Editor");
    }

    //=====================================================
    // * 데이터 변수 *
    //=====================================================

    /// <summary>
    /// Editor에 나타낼 Scriptable Objects
    /// </summary>
    private List<SkillData> _scriptableObjects = new List<SkillData>();

    //=====================================================
    // * GUI 초기화 *
    //=====================================================

    // Editor GUI 생성
    public void CreateGUI()
    {
        LoadAllData();

        CreateUIElements();
        CreateUI_Toolbar();
        CreateUI_ListView();
        CreateUI_Content();
    }

    private VisualElement _toolbarVisualElement;
    private VisualElement _listVisualElement;
    private VisualElement _contentVisualElement;

    /// <summary>
    /// UI 배치를 위한 공간 만들기
    /// </summary>
    private void CreateUIElements()
    {
        // 상단 액션 바
        _toolbarVisualElement = new VisualElement();
        _toolbarVisualElement.style.minHeight = 20;
        _toolbarVisualElement.style.maxHeight = 20;
        _toolbarVisualElement.style.flexShrink = 0;
        _toolbarVisualElement.style.backgroundColor = new Color(0.18f, 0.18f, 0.18f);
        _toolbarVisualElement.style.borderBottomWidth = 1;
        _toolbarVisualElement.style.borderBottomColor = new Color(0.1f, 0.1f, 0.1f);

        // 하단 공간
        var container = new VisualElement();
        container.style.flexDirection = FlexDirection.Row;
        container.style.flexGrow = 1;

        // 리스트
        _listVisualElement = new VisualElement();
        _listVisualElement.style.minWidth = 150;
        _listVisualElement.style.flexShrink = 0;
        _listVisualElement.style.borderRightWidth = 1;
        _listVisualElement.style.borderRightColor = new Color(0.1f, 0.1f, 0.1f);
        _listVisualElement.style.marginLeft = 5;
        _listVisualElement.style.marginTop = 5;

        // 컨텐츠
        _contentVisualElement = new VisualElement();
        _contentVisualElement.style.minWidth = 250;
        _contentVisualElement.style.flexGrow = 1;
        _contentVisualElement.style.marginLeft = 5;
        _contentVisualElement.style.marginTop = 5;

        container.Add(_listVisualElement);
        container.Add(_contentVisualElement);
        rootVisualElement.Add(_toolbarVisualElement);
        rootVisualElement.Add(container);
    }

    /// <summary>
    /// Toolbar UI 생성
    /// </summary>
    private void CreateUI_Toolbar()
    {
        var menu = new ToolbarMenu();
        menu.text = "File";

        menu.style.maxWidth = 45;
        menu.style.minHeight = 19;

        menu.menu.AppendAction("New", DeleteAllContentData);
        menu.menu.AppendAction("Delete", DeleteChosenFile);
        menu.menu.AppendAction("Save", CreateFileFromContent);

        _toolbarVisualElement.Add(menu);
    }

    private ListView _ListPane;

    /// <summary>
    /// ListView UI 생성
    /// </summary>
    private void CreateUI_ListView()
    {
        _ListPane = new ListView();
        _listVisualElement.Add(_ListPane);

        _ListPane.makeItem = GetListLabel;
        _ListPane.bindItem = (item, index) => { (item as Label).text = _scriptableObjects[index].Name; };
        _ListPane.itemsSource = _scriptableObjects;
        _ListPane.itemsChosen += GetClickedData;
    }

    /// <summary>
    /// ListView 에서 Item 의 형식을 보내주는 함수입니다.
    /// </summary>
    /// <returns></returns>
    private Label GetListLabel()
    {
        var label = new Label();
        label.style.unityTextAlign = TextAnchor.MiddleLeft;
        label.style.fontSize = 14;

        return label;
    }

    private VisualElement _spritePane;
    private VisualElement _notationPane;
    private VisualElement _valuePane;

    private ObjectField _spriteField;
    private UnsignedIntegerField _indexField;
    private TextField _nameField;
    private TextField _descriptionField;

    private UnsignedIntegerField _maxlevelField;
    private UnsignedIntegerField _preRequisiteSkillField;

    /// <summary>
    /// Content UI 생성
    /// </summary>
    private void CreateUI_Content()
    {
        _spritePane = new VisualElement();
        _spritePane.style.minHeight = 100;
        _spritePane.style.maxHeight = 100;

        _notationPane = new VisualElement();
        _notationPane.style.minHeight = 100;
        _notationPane.style.maxHeight = 100;

        _valuePane = new VisualElement();
        _valuePane.style.minHeight = 100;
        _valuePane.style.maxHeight = 100;

        _contentVisualElement.Add(_spritePane);
        _contentVisualElement.Add(_notationPane);
        _contentVisualElement.Add(_valuePane);

        // 항목 당 라벨
        var spriteLabel = new Label();
        spriteLabel.text = "Sprite";
        spriteLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        _spritePane.Add(spriteLabel);

        var notationLabel = new Label();
        notationLabel.text = "Notation";
        notationLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        _notationPane.Add(notationLabel);

        var valueLabel = new Label();
        valueLabel.text = "Value";
        valueLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        _valuePane.Add(valueLabel);

        // 스킬 아이콘 이미지
        _spriteField = new ObjectField();
        _spriteField.label = "UI 아이콘";
        _spriteField.objectType = typeof(Sprite);
        _spritePane.Add(_spriteField);

        // 스킬 번호
        _indexField = new UnsignedIntegerField();
        _indexField.label = "스킬 번호";
        _notationPane.Add(_indexField);

        // 스킬 이름
        _nameField = new TextField();
        _nameField.label = "스킬 이름";
        _notationPane.Add(_nameField);

        // 스킬 설명
        _descriptionField = new TextField();
        _descriptionField.label = "스킬 설명";
        _descriptionField.multiline = true;
        _descriptionField.verticalScrollerVisibility = ScrollerVisibility.Auto;
        _notationPane.Add(_descriptionField);

        // 최대 스킬 레벨
        _maxlevelField = new UnsignedIntegerField();
        _maxlevelField.label = "스킬 최대 레벨";
        _valuePane.Add(_maxlevelField);

        // 선행 스킬
        _preRequisiteSkillField = new UnsignedIntegerField();
        _preRequisiteSkillField.label = "선행 스킬 번호(Index)";
        _valuePane.Add(_preRequisiteSkillField);
    }

    //=====================================================
    // * 기타 로직 함수 *
    //=====================================================

    /// <summary>
    /// Asset폴더 내 Scriptable Object들을 모두 가져옵니다.
    /// </summary>
    private void LoadAllData()
    {
        _scriptableObjects.Clear();

        var scriptableObjectGuids = AssetDatabase.FindAssets("t:SkillData");
        foreach (var guid in scriptableObjectGuids)
        {
            _scriptableObjects.Add(AssetDatabase.LoadAssetAtPath<SkillData>(AssetDatabase.GUIDToAssetPath(guid)));
        }
    }

    /// <summary>
    /// Editor부분의 UI를 업데이트 합니다.
    /// </summary>
    private void UpdateContent(SkillData data)
    {
        _spriteField.value = data.IconSprite as Object;
        _indexField.value = data.Index;
        _nameField.value = data.Name;
        _descriptionField.value = data.Description;
        _maxlevelField.value = data.MaxLevel;
        _preRequisiteSkillField.value = data.PrerequisiteSkill;
    }

    private void UpdateList()
    {
        LoadAllData();
        _ListPane.RefreshItems();
    }


    //=====================================================
    // * 이벤트 액션 함수 *
    //=====================================================

    /// <summary>
    /// Scriptable Object 파일을 생성합니다.
    /// </summary>
    private void DeleteAllContentData(DropdownMenuAction action)
    {
        var data = ScriptableObject.CreateInstance<SkillData>();

        data.IconSprite = null;
        data.Index = 0;
        data.Name = string.Empty;
        data.Description = string.Empty;
        data.MaxLevel = 0;
        data.PrerequisiteSkill = 0;

        UpdateContent(data);
    }

    /// <summary>
    /// 현재 에디터에 입력 된 값을 에셋 형태로 저장합니다.
    /// </summary>
    private void CreateFileFromContent(DropdownMenuAction action)
    {
        if (_nameField.value.Length <= 0)
            return;

        var data = ScriptableObject.CreateInstance<SkillData>();

        data.IconSprite = _spriteField.value as Sprite;
        data.Index = _indexField.value;
        data.Name = _nameField.value;
        data.Description = _descriptionField.value;
        data.MaxLevel = _maxlevelField.value;
        data.PrerequisiteSkill = _preRequisiteSkillField.value;

        string path = $"Assets/Resources/Scriptable Objects/{data.Name}.asset";
        AssetDatabase.CreateAsset(data, path);

        UpdateList();
    }

    private void DeleteChosenFile(DropdownMenuAction action)
    {
        if (_ListPane.selectedIndex != -1)
        {
            var data = _ListPane.selectedItem as SkillData;

            string path = $"Assets/Resources/Scriptable Objects/{data.Name}.asset";
            AssetDatabase.DeleteAsset(path);
        }
    }

    /// <summary>
    /// List에서 클릭한 데이터를 GUI에 띄웁니다.
    /// </summary>
    private void GetClickedData(IEnumerable<object> data)
    {
        // Linq
        UpdateContent(data.First<object>() as SkillData);
    }
}
