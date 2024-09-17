using Global.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Local.UI.UseCases.Common
{
   

    public class MainMenu_UIManager : UIManager
    {
        [SerializeField] private GameObject buttonBoard;


        protected override void Awake()
        {
            base.Awake();
            InitializeUI();
        }


        public override void InitializeUI()
        {
            _panels[UIPanel.UseCases_Common.MainMenu] = buttonBoard;
        }

        public void Start()
        {
            ShowMenuBoard();
        }

        public void ShowMenuBoard() => ShowPanel(UIPanel.UseCases_Common.MainMenu);
        public void HideMenuBoard() => HidePanel(UIPanel.UseCases_Common.MainMenu);

    }


}


