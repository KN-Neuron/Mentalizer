using Global.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.UI.UseCases.VSGame
{
    public class VSGameUIManager : UIManager
    {
        [SerializeField] private GameObject startingPanel;
        [SerializeField] private GameObject playerPanel;


        protected override void Awake()
        {
            base.Awake();
            InitializeUI();
        }

        public override void InitializeUI()
        {
            _panels[UIPanel.UseCases_VSGame.StartingPanel] = startingPanel;
            _panels[UIPanel.UseCases_VSGame.PlayerPanel] = playerPanel;
        }

        public void Start()
        {
            ShowStartingPanel();
        }

        public void ShowStartingPanel()
        {
            HideAllPanels();

            ShowPanel(UIPanel.UseCases_VSGame.StartingPanel);
        }

        public void ShowPlayerPanel()
        {
            HideAllPanels();

            ShowPanel(UIPanel.UseCases_VSGame.PlayerPanel);
        }



    }
}



