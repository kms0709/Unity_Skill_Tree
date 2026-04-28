using UnityEngine;
using UnityEngine.UI;

public class SkillTreeButton : MonoBehaviour
{
    [SerializeField] private SkillData skillData;

    void Start()
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(96, 96);

        if (skillData != null)
        {
            GetComponent<Image>().sprite = skillData.IconSprite;
        }
    }

    void Update()
    {
        
    }
}
