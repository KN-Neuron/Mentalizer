using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Classifier
{
    public interface IClassifier
    {
        public void ReceiveData(DataPreprocessedEvent data);
        public void UseClassifier();
        public void SendData(DataClassifiedEvent data);
    }
}

