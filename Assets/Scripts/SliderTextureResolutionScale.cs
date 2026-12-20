// ------------------------------------------------------------
// @file       SliderTextureResolutionScale.cs
// @brief
// @author     zheliku
// @Modified   2025-12-21 19:17:05
// @Copyright  Copyright (c) 2025, zheliku
// ------------------------------------------------------------


using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class SliderTextureResolutionScale : MonoBehaviour
{
    [SerializeField] [Range(1, 2)]
    private float _eyeTextureResolutionScale = 1.2f;

    [SerializeField]
    private TextMeshProUGUI _showText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnSliderValueChanged(_eyeTextureResolutionScale * 10);
    }

    public void OnSliderValueChanged(float value)
    {
        value = Mathf.Clamp(value / 10, 1, 2);
        
        _eyeTextureResolutionScale           = value;
        XRSettings.eyeTextureResolutionScale = value;
        
        _showText.text = $"{value:F1}";
    }
}