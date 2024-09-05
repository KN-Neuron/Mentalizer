using Global.UI;
using UnityEngine;

namespace Local.BNMManager.Testing
{
    public class GameMTestUIManager : UIManager
    {
        [SerializeField] private GameObject buttonBoard;


        protected override void Awake()
        {
            base.Awake();
            InitializeUI();
        }

        public override void InitializeUI()
        {
            _panels[UIPanel.GameMTest.ButtonBoard] = buttonBoard;
        }

        public void Start()
        {
            ShowButtonBoard();
        }

        public void ShowButtonBoard()
        {
            ShowPanel(UIPanel.GameMTest.ButtonBoard);
        }



    }
}


