using Python.Runtime;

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
        private dynamic NotchFilterData(dynamic data, dynamic options)
        {
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");
                dynamic mne = Py.Import("mne");
                dynamic mne_io = Py.Import("mne.io");

                float notchFreq = options.notch_freq;
                float sfreq = options.sfreq;

                dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });
                dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));

                dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, data.shape[1]), info: info);

                raw.notch_filter(freqs: notchFreq);

                return raw.get_data();
            }
        }
    }
}
