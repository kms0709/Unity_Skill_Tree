using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
[CustomEditor(typeof(ButtonCreator))]
public class CreateInspector : Editor
{
    public override void OnInspectorGUI()
    {
        base.DrawDefaultInspector();

        if (GUILayout.Button("Create UI Buttons"))
        {
            ButtonCreator component = target as ButtonCreator;
            component.CreateUIButtons();
        }
    }
}
#endif

public class ButtonCreator : MonoBehaviour
{
    public void CreateUIButtons()
    {
        // 에셋에 있는 스크립터블 오브젝트 불러오기
        List<SkillData> _scriptableObjects = new List<SkillData>();
        var scriptableObjectGuids = AssetDatabase.FindAssets("t:SkillData");
        foreach (var guid in scriptableObjectGuids)
        {
            _scriptableObjects.Add(AssetDatabase.LoadAssetAtPath<SkillData>(AssetDatabase.GUIDToAssetPath(guid)));
        }

        foreach (var so in _scriptableObjects)
        {
            GameObject obj = new GameObject("Button");
            obj.transform.position = this.transform.position;

            obj.AddComponent<Image>();
            obj.AddComponent<Button>();
            SkillTreeButton script = obj.AddComponent<SkillTreeButton>();
            script.SkillData = so;
            script.InitButton();

            obj.transform.parent = this.transform;
        }
    }
}