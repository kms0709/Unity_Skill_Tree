using UnityEngine;

public class UILineRenderer : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    
    [SerializeField]
    RectTransform[] transforms;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    private void Start()
    {
        int index = 0;
        foreach(var transform in transforms)
        {
            _lineRenderer.SetPosition(index++, transform.position);
        }
    }
}
