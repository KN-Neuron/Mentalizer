using Local.BNMManager.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoringEventButtonController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;  
    [SerializeField] private Button button;        
    [SerializeField] private string eventName = "BORING AH GAME";  
    [SerializeField] private float eventValue = 100f;  

    private void Start()
    {
        if (button != null && gameManager != null)
        {
            button.onClick.AddListener(() => gameManager.TriggerEvent(eventName, (int)eventValue));
        }
    }

    public void SetEventValue(float newValue)
    {
        eventValue = newValue; 
    }
}
