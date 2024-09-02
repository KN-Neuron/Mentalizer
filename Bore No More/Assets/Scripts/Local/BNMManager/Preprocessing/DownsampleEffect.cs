using Python.Runtime;

namespace Local.BNMManager.Preprocessing
{
    public class DownsampleEffect : PPEffect
    {
        public DownsampleEffect()
        {
            name = "Downsample";
            preprocessingMethod = DownsampleData;
        }

        private dynamic DownsampleData(dynamic data, int sfreq)
        {
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");
                dynamic mne = Py.Import("mne");
                dynamic mne_io = Py.Import("mne.io");

                dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });
                dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));
                dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, data.shape[1]), info: info);

                raw.resample(250);
                return raw.get_data();
            }
        }
    }
}
