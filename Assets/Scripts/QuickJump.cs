// ------------------------------------------------------------
// @file       QuickJump.cs
// @brief
// @author     zheliku
// @Modified   2025-12-20 03:59:54
// @Copyright  Copyright (c) 2025, zheliku
// ------------------------------------------------------------


using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuickJump : MonoBehaviour
{
    [SerializeField]
    private InputActionReference _leftPrimaryButton;

    [SerializeField]
    private InputActionReference _leftSecondaryButton;

    [SerializeField]
    private List<Platform> _targetPlatforms;

    private Player _player;
    private int    _currentTargetIndex = -1;

    private void OnEnable()
    {
        _player = FindFirstObjectByType<Player>();

        _leftPrimaryButton.action.performed   += OnLeftPrimaryButtonPressed;
        _leftSecondaryButton.action.performed += OnLeftSecondaryButtonPressed;
    }

    private void OnDisable()
    {
        _leftPrimaryButton.action.performed   -= OnLeftPrimaryButtonPressed;
        _leftSecondaryButton.action.performed -= OnLeftSecondaryButtonPressed;
    }

    private void OnTriggerEnter(Collider other)
    {
        var platform = other.GetComponent<Platform>();
        if (platform)
        {
            if (_targetPlatforms.Contains(platform))
            {
                _currentTargetIndex = _targetPlatforms.IndexOf(platform);
            }
        }
    }

    private void OnLeftPrimaryButtonPressed(InputAction.CallbackContext obj)
    {
        Jump2TargetPlatform(-1);
    }

    private void OnLeftSecondaryButtonPressed(InputAction.CallbackContext obj)
    {
        Jump2TargetPlatform(1);
    }

    private void Jump2TargetPlatform(int offset)
    {
        var newIndex = Mathf.Clamp(_currentTargetIndex + offset, 0, _targetPlatforms.Count - 1);
        
        var target = _targetPlatforms[newIndex];
        _player.transform.position = target.transform.position;
        _player.transform.rotation = target.transform.rotation;
        
        _currentTargetIndex = newIndex;
    }
}