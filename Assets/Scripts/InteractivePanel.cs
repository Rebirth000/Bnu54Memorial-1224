using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class InteractivePanel : MonoBehaviour
{
    [SerializeField]
    private InputActionProperty _showAction;

    [SerializeField]
    private InputActionProperty _moveAction;

    [SerializeField] [Range(1, 10)]
    private float _moveSpeed = 5;

    [SerializeField] [MinMaxRange(0.5f, 10)]
    private Vector2 _minMaxZRange;

    [field: SerializeField]
    public UnityEvent OnPanelShow { get; set; }

    [field: SerializeField]
    public UnityEvent OnPanelHide { get; set; }

    private bool _isShown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _showAction.action.performed += SwitchPanelVisibility;
        _moveAction.action.performed += MovePanel;

        if (!_showAction.reference)
        {
            _showAction.action.Enable();
        }

        if (!_moveAction.reference)
        {
            _moveAction.action.Enable();
        }

        gameObject.SetActive(_isShown);
    }

    private void OnDestroy()
    {
        _showAction.action.performed -= SwitchPanelVisibility;
        _moveAction.action.performed -= MovePanel;

        if (!_showAction.reference)
        {
            _showAction.action.Disable();
        }

        if (!_moveAction.reference)
        {
            _moveAction.action.Disable();
        }
    }

    private void SwitchPanelVisibility(InputAction.CallbackContext callbackContext)
    {
        _isShown = !_isShown;
        gameObject.SetActive(_isShown);

        if (_isShown)
        {
            OnPanelShow?.Invoke();
            _moveAction.action.Enable();
        }
        else
        {
            OnPanelHide?.Invoke();
            _moveAction.action.Disable();
        }
    }

    private void MovePanel(InputAction.CallbackContext callbackContext)
    {
        var input  = callbackContext.ReadValue<Vector2>();
        var deltaX = input.x * _moveSpeed * Time.deltaTime;
        var deltaZ = input.y * _moveSpeed * Time.deltaTime;

        transform.localPosition = new Vector3(
            transform.localPosition.x + deltaX,
            transform.localPosition.y,
            Mathf.Clamp(transform.localPosition.z + deltaZ, _minMaxZRange.x, _minMaxZRange.y)
        );
    }
}


public class MinMaxRangeAttribute : PropertyAttribute
{
    public float min;
    public float max;

    public MinMaxRangeAttribute(float min, float max)
    {
        this.min = min;
        this.max = max;
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(MinMaxRangeAttribute))]
public class MinMaxRangeDrawer : PropertyDrawer
{
    // 定义数值框的宽度
    private const float FieldWidth = 45f;
    // 定义各元素之间的间距
    private const float Spacing = 5f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // 检查属性类型是否为 Vector2
        if (property.propertyType != SerializedPropertyType.Vector2)
        {
            EditorGUI.LabelField(position, label.text, "仅支持 Vector2");
            return;
        }

        MinMaxRangeAttribute attr  = (MinMaxRangeAttribute) attribute;
        Vector2              range = property.vector2Value;
        float                min   = range.x;
        float                max   = range.y;

        // 开始绘制属性（支持 Prefab 撤销和多选）
        label = EditorGUI.BeginProperty(position, label, property);

        // 1. 绘制左侧的标签（Label）
        position = EditorGUI.PrefixLabel(position, label);

        // 2. 计算三个部分的矩形区域
        // 左侧数值框
        Rect minFieldRect = new Rect(position.x, position.y, FieldWidth, position.height);

        // 中间滑动条（总宽度减去两端输入框和间距）
        Rect sliderRect = new Rect(
            position.x + FieldWidth + Spacing,
            position.y,
            position.width - (FieldWidth * 2) - (Spacing * 2),
            position.height
        );

        // 右侧数值框
        Rect maxFieldRect = new Rect(
            position.x + position.width - FieldWidth,
            position.y,
            FieldWidth,
            position.height
        );

        // 3. 绘制并获取交互结果
        EditorGUI.BeginChangeCheck();

        // 左端：手动输入最小值
        min = EditorGUI.FloatField(minFieldRect, min);

        // 中间：双向滑动条
        EditorGUI.MinMaxSlider(sliderRect, ref min, ref max, attr.min, attr.max);

        // 右端：手动输入最大值
        max = EditorGUI.FloatField(maxFieldRect, max);

        // 4. 逻辑限制：防止数值越界或最小值超过最大值
        if (EditorGUI.EndChangeCheck())
        {
            min                   = Mathf.Clamp(min, attr.min, max);
            max                   = Mathf.Clamp(max, min, attr.max);
            property.vector2Value = new Vector2(min, max);
        }

        EditorGUI.EndProperty();
    }
}
#endif