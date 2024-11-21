using System;
using Local.BNMManager.DataBus;
using Python.Runtime;
using UnityEngine;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    [System.Serializable]
    public class NotchFilterEffect : PPEffect
    {
        public float notchFreq;
        public float sfreq;

        public override string ToString()
        {
            return $"{base.EffectName}: notchFreq={notchFreq}, sfreq={sfreq}";
        }

        public NotchFilterEffect()
        {
        }

        // TODO: Replace this method with public void ProcessData(Matrix data) 
        public override Tuple<Matrix, bool> ProcessData(Matrix dataMatrix)
        {
            dynamic data = dataMatrix.data;
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");
                dynamic mne = Py.Import("mne");
                dynamic mne_io = Py.Import("mne.io");

                float notchFreq = this.notchFreq;
                float sfreq = this.sfreq;

                dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });
                dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));

                dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, data.shape[1]), info: info);

                raw.notch_filter(freqs: notchFreq);

                data = raw.get_data();
            }
            dataMatrix.data = data;
            Debug.Log("notchFilterEffect" + data);
            return new Tuple<Matrix, bool>(dataMatrix, true);
        }
    }
}
