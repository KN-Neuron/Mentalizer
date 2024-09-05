using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Global.UI
{
    //This manager is responsible for managing UI elements that are shared on all scenes
    public class GlobalUIManager : UIManager
    {
        public static GlobalUIManager Instance { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            Instance = this;
        }

        public override void InitializeUI()
        {
            // Initialize UI elements
        }


    }
  
}
