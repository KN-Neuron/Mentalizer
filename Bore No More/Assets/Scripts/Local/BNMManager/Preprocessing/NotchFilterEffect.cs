using Python.Runtime;

namespace Local.BNMManager.Preprocessing
{
    public class NotchFilterEffect : PPEffect
    {
        public NotchFilterEffect()
        {
            name = "Notch Filter";
            preprocessingMethod = NotchFilterData;
        }

        private dynamic NotchFilterData(dynamic data, int sfreq)
        {
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");
                dynamic mne = Py.Import("mne");
                dynamic mne_io = Py.Import("mne.io");

                dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });
                dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));
                dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, data.shape[1]), info: info);

                raw.notch_filter(freqs: 50);
                return raw.get_data(); // notify databus
            }
        }
    }
}
