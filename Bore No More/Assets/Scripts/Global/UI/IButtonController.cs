using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public interface IButtonController
{
    void AddListener(UnityAction listener);
    void RemoveListener(UnityAction listener);
    void Trigger();
    void SetEnabled(bool enabled);
}
