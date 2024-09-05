using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Classifier
{
    public class Classifier : MonoBehaviour, IClassifier
    {

        // Bêdzie kilka klasyfikatorów i kilka preprocessingów, proponuje podawaæ topic w metodzie Register(), ¿eby konkretny klasyfikator dostawa³ dane z odpowiedniego miejsca ~~Kuba
        //oprocz podlaczenia do databusa tutaj jeszcze jest miejsce na model klasyfikatora, tylko nwm czy to jakis onnx czy cos innego w koncu

        private EventBinding<DataPreprocessedEvent> _dataPreprocessedBinding;
        private void OnEnable()
        {
            _dataPreprocessedBinding = new EventBinding<DataPreprocessedEvent>(ReceiveData);
            EventBus<DataPreprocessedEvent>.Register(_dataPreprocessedBinding);
        }
        

        public void ReceiveData(DataPreprocessedEvent data)
        {
            throw new System.NotImplementedException();
            //tutaj sobie wyobrazam wypakowanie tych danych do jaiegos prostego formatu i przekazanie do UseClassifier

        }

        public void UseClassifier()
        {

            //tutaj wyobrazam sobie uzycie klasyfikatora 
            throw new System.NotImplementedException();
            //po dzialaniu wynik zwraca poprzez SendData
        }

        public void SendData(DataClassifiedEvent data)
        {
            EventBus<DataClassifiedEvent>.Raise(data);
            //ten sygnal powinien powedrowac juz do czegos co na podstawie stanu gracza podejmie jakies akcje
        }
    }
}