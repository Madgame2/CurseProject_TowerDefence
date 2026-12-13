using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public abstract class NpcHelthBarViewBase : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform fill;
    [SerializeField] private Camera targetCamera;

    [Header("Debug")]
    [SerializeField, Range(0f, 1f)]
    private float _value = 1f;

    private float maxWidth;

    public void Initialize(Camera camera)
    {
        targetCamera = camera;
    }
    
    public float Value
    {
        get => _value;
        set
        {
            _value = Mathf.Clamp01(value);
            UpdateFill();
        }
    }

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        CacheMaxWidth();
        UpdateFill();
    }

    private void OnEnable()
    {
        CacheMaxWidth();
        UpdateFill();
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
            return;

        transform.rotation = targetCamera.transform.rotation;
    }

    private void OnValidate()
    {
        _value = Mathf.Clamp01(_value);
        CacheMaxWidth();
        UpdateFill();
    }

    private void CacheMaxWidth()
    {
        if (fill == null || fill.parent == null)
            return;

        RectTransform parent = fill.parent as RectTransform;

        if (parent != null)
            maxWidth = parent.rect.width;
    }

    private void UpdateFill()
    {
        if (fill == null)
            return;

        fill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            maxWidth * _value
        );
    }
}



