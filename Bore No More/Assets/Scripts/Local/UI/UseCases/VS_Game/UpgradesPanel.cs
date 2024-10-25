using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using SO.UseCases.VS_Game;
using Local.VS_Game;

namespace Local.UI.UseCases.VSGame
{
    public class UpgradesPanel : MonoBehaviour
    {
        //Lists are organized based on objects in scene from left to right
        [SerializeField] private List<UpgradeButtonController> _upgradeButtonControllers;
        [SerializeField] private List<TMP_Text> _descriptions;


        public void PreparePanels(List<UpgradeOption> upgradeOptions)
        {
            for (int i = 0; i < upgradeOptions.Count; i++)
            {
                Debug.Log(" Description: " + upgradeOptions[i].description + " Length: " + upgradeOptions.Count);
                _descriptions[i].text = upgradeOptions[i].description;
                UpgradeOption upgradeOption = upgradeOptions[i];

                _upgradeButtonControllers[i].SetupButton(upgradeOptions[i], () => OnUpgradeSelected(upgradeOption));
            }
        }

        private void OnUpgradeSelected(UpgradeOption selectedUpgrade)
        {
            Debug.Log("Selected Upgrade: " + selectedUpgrade.description);
            GameManager.Instance.ApplySelectedUpgrade(selectedUpgrade);
        }
    }

}

