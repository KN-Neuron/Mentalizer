using SO.BNMManager;
using SO.Device;
using SO.Preprocessing;
using SO.Classifier;
using SO.GameIntegration;
using UnityEngine;
using System.Collections.Generic;
using Local.BNMManager.Classifier;
using Local.BNMManager.Game;
using Local.BNMManager.Device;
using Local.BNMManager.Preprocessing;

namespace Local.BNMManager
{


    public class BNMManager : MonoBehaviour
    {
        #region Manager
        static public BNMManager Instance;

        [SerializeField] private BNMConfig _config;
        #endregion

        #region Components
        [SerializeField] private DeviceManager _deviceManager;
        [SerializeField] private PreprocessingManager _preprocessingManager;
        [SerializeField] private ClassifierManager _classifierManager;
        [SerializeField] private GameManager _gameManager;

        private List<ISubManager> _subManagers = new List<ISubManager>();
        #endregion


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);

                Debug.Log("BNMManager is awake");
                //Load and init submanagers
                SetSubManagers();

                LoadConfigAll();
                BindAll();
                InitAll();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void SetSubManagers()
        {
            _subManagers.Add(_deviceManager);
            _subManagers.Add(_preprocessingManager);
            _subManagers.Add(_classifierManager);
            _subManagers.Add(_gameManager);
        }


        private void LoadConfigAll()
        {
            DeviceConfig deviceConfig = _config.deviceConfig;
            PreprocessingConfig preprocessingConfig = _config.preprocessingConfig;
            ClassifierConfig classifierConfig = _config.classifierConfig;
            GameIntegrationConfig gameConfig = _config.gameIntegrationConfig;

            _deviceManager.Load(deviceConfig);
            _preprocessingManager.Load(preprocessingConfig); 
            _classifierManager.Load(classifierConfig);
            _gameManager.Load(gameConfig);
        }

        private void InitAll()
        {
            _subManagers.ForEach(x => x?.Init());
        }

        private void BindAll()
        {
            _subManagers.ForEach(x => x?.Bind());
        }

        private void OnDisable()
        {
            StopCollecting();
        }


        #region BNM Facade

        public void ReconnectDevice()
        {
            //To implement
        }

        public void GetRawData()
        {
            //To implement
        }

        public void GetProcessedData()
        {
            //To implement
        }

        public void GetClassifierOutput()
        {
            //To implement
        }

        public void StopCollecting()
        {
            _deviceManager.StopCollecting();
        }

        public void RegisterToEvent(string eventName,IGameMListener listener)
        {
            _gameManager.RegisterListener(eventName, listener);
        }

        public void UnregisterFromEvent(string eventName, IGameMListener listener)
        {
            _gameManager.UnregisterListener(eventName, listener);
        }

        public void SendNewGameValue(float newValue, string eventName)
        {
            Debug.Log("Sending new game value");
            _gameManager.CheckConditions(newValue, eventName);
        }


        #endregion

    }
}
