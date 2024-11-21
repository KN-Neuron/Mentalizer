using System;
using Local.BNMManager.DataBus;
using Python.Runtime;
using UnityEngine;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    [System.Serializable]
    public class FilterEffect : PPEffect
    {
        public float lowFreq;
        public float highFreq;
        public float sfreq;

        public override string ToString()
        {
            return $"{base.EffectName}: lowFreq={lowFreq}, highFreq={highFreq}, sfreq={sfreq}";
        }

        public FilterEffect()
        {
        }

        public override Tuple<Matrix, bool> ProcessData(Matrix dataMatrix)
        {
            dynamic data = dataMatrix.data;
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");
                dynamic mne = Py.Import("mne");
                dynamic mne_io = Py.Import("mne.io");

                float lowFreq = this.lowFreq;
                float highFreq = this.highFreq;
                float sfreq = this.sfreq;

                // Setting up channel information
                dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });
                dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));

                // Create a RawArray with the data and apply bandpass filter
                dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, data.shape[1]), info: info);
                raw.filter(l_freq: lowFreq, h_freq: highFreq);

                // Update dataMatrix with the filtered data
                data = raw.get_data();
            }
            dataMatrix.data = data;
            Debug.Log("FilterEffect: Filtered data applied");
            return new Tuple<Matrix, bool>(dataMatrix, true);
        }
    }
}
