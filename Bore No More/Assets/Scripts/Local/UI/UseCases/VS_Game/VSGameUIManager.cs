using Global.UI;
using SO.UseCases.VS_Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.UI.UseCases.VSGame
{
    public class VSGameUIManager : UIManager
    {
        [SerializeField] private GameObject startingPanel;
        [SerializeField] private GameObject playerPanel;
        [SerializeField] private GameObject upgradePanel;


        protected override void Awake()
        {
            base.Awake();
            InitializeUI();
        }

        public override void InitializeUI()
        {
            _panels[UIPanel.UseCases_VSGame.StartingPanel] = startingPanel;
            _panels[UIPanel.UseCases_VSGame.PlayerPanel] = playerPanel;
            _panels[UIPanel.UseCases_VSGame.UpgradePanel] = upgradePanel;
        }

        public void Start()
        {
           /* ShowStartingPanel();*/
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

        public void ShowUpgradePanel(List<UpgradeOption> upgradesSelection)
        {
            HideAllPanels();
            UpgradesPanel upgradesPanel = _panels[UIPanel.UseCases_VSGame.UpgradePanel].GetComponent<UpgradesPanel>();
            upgradesPanel.PreparePanels(upgradesSelection);
            ShowPanel(UIPanel.UseCases_VSGame.UpgradePanel);
        }





    }
}



