using Local.BNMManager.DataBus;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Local.UI.UseCases.Common
{

    public class VSGameButtonController :  MonoBehaviour, IButtonController
    {
        [SerializeField] Button button;


        public void AddListener(UnityAction listener)
        {
            button.onClick.AddListener(listener);
        }


        public void RemoveListener(UnityAction listener)
        {
            button.onClick.RemoveListener(listener);
        }

        public void SetEnabled(bool enabled)
        {
            button.enabled = enabled;
        }

        public void Trigger()
        {
            button.onClick.Invoke();
        }

 
    }
}


