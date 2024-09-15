using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Preprocessing
{
    public interface IPreprocessPipeline
    {
        public void StartPreprocessing();
        public void Flush();
    }
}

