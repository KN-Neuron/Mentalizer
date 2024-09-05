using System;
using UnityEngine.UI;

public interface IButtonController
{
    void AddListener(Action listener);
    void RemoveListener(Action listener);
    void Trigger();
    void SetEnabled(bool enabled);
}
