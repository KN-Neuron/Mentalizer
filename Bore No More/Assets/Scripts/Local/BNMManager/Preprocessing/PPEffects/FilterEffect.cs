using Python.Runtime;
using UnityEngine;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    [System.Serializable]
    public class FilterEffect : PPEffect
    {
        public float lowFreq;
        public float highFreq;
        
        private float _sfreq;
        
        public override string ToString()
        {
            return $"{base.EffectName}: lowFreq={lowFreq}, highFreq={highFreq}, sfreq={_sfreq}";
        }
        
        public float sfreq
        {
            get => _sfreq;
            set
            {
                Debug.Log("Settings sfreq");
                _sfreq = value;
            }
        }

        public FilterEffect()
        {
        }

        // TODO: Replace this method with public void ProcessData(Matrix data) 
        private dynamic FilterData(dynamic data, dynamic options)
        {
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");
                dynamic mne = Py.Import("mne");
                dynamic mne_io = Py.Import("mne.io");

                float lowFreq = options.low_freq;
                float highFreq = options.high_freq;
                float sfreq = options.sfreq;

                dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });
                dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));

                dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, data.shape[1]), info: info);

                raw.filter(l_freq: lowFreq, h_freq: highFreq);

                return raw.get_data();
            }
        }
    }
}
