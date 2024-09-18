using System;
using System.Collections.Generic;
using UnityEngine;

namespace Global.UI
{
    public abstract class UIManager : MonoBehaviour
    {
        protected Dictionary<object, GameObject> _panels;

        protected virtual void Awake()
        {
            _panels = new Dictionary<object, GameObject>();
        }

        public abstract void InitializeUI();

        public void ShowPanel<T>(T panel) where T : Enum
        {
            if (_panels.ContainsKey(panel))
            {
                _panels[panel].SetActive(true);
            }
            else
            {
                Debug.LogWarning($"Panel {panel} not found!");
            }
        }

        public void HidePanel<T>(T panel) where T : Enum
        {
            if (_panels.ContainsKey(panel))
            {
                _panels[panel].SetActive(false);
            }
            else
            {
                Debug.LogWarning($"Panel {panel} not found!");
            }
        }

        public void HideAllPanels()
        {
            foreach (var panel in _panels)
            {
                panel.Value.SetActive(false);
            }
        }
        
    }
}
