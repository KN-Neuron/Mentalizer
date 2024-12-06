using SO.Preprocessing;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;
using Python.Included;
using Python.Runtime;
using System.Threading.Tasks;

namespace Local.BNMManager.Preprocessing
{
    public class PreprocessingManager : MonoBehaviour, ISubManager
    {
        PreprocessingConfig _config;
        // TODO: pipelinesThreads

        public async Task Load(IConfig config)
        {
            await Installer.SetupPython();
            Installer.TryInstallPip(); // this has to be without await! Don't listen to VS warning!
            Installer.PipInstallModule("mne");
            Installer.PipInstallModule("numpy");

            // inicjalizacja
            _config = config as PreprocessingConfig; 
        }

        public void Init()
        {
            foreach (var pipeline in _config!.preprocessingPipelines)
            {
                pipeline.CreateEffects();
                // TODO: run in separate thread <-take care of it later         
            }
        }

        public void Bind()
        {
        }
    }
}