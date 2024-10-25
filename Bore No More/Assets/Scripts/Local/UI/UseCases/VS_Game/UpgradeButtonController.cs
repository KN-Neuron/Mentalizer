using SO.UseCases.VS_Game;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UpgradeButtonController : MonoBehaviour, IButtonController
{
    [SerializeField] private Button _button;

    private UpgradeOption _upgradeOption;
    private UnityAction _listener;

    public void SetupButton(UpgradeOption upgradeOption, UnityAction listener)
    {
        _upgradeOption = upgradeOption;
        _listener = listener;


        _button.onClick.RemoveAllListeners(); 
        _button.onClick.AddListener(_listener); 

        SetEnabled(true); 
    }

    public void AddListener(UnityAction listener)
    {
        _button.onClick.AddListener(listener);
    }

    public void RemoveListener(UnityAction listener)
    {
        _button.onClick.RemoveListener(listener);
    }

    public void SetEnabled(bool enabled)
    {
        _button.interactable = enabled; 
    }

    public void Trigger()
    {
        _button.onClick.Invoke(); 
    }
}
