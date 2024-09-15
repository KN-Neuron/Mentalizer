using SO.Preprocessing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Preprocessing
{
    public class PreprocessingManager : MonoBehaviour, ISubManager
    {

        public PreprocessingConfig preprocessingConfig;
        private IPreprocessPipeline _preprocessor;

        public void Bind()
        {
            throw new System.NotImplementedException();
        }

        public void Init()
        {
            //tutaj trzeba zaimplementowaæ tworzenie pipeline'u np jakims factory albo poprostu poprzez rozbudowany konstruktor (?) ktory na bazie configa ustali elementy pipeline'u
            throw new System.NotImplementedException();
        }

        public void Load(IConfig config)
        {
            if(config != null)
            {
                preprocessingConfig = config as PreprocessingConfig;
                Debug.Log("Preprocessing config loaded");
            }
        }

    }
}
