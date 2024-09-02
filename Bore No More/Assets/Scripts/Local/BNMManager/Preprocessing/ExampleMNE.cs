using System.Threading.Tasks;
using UnityEngine;
using Python.Included;
using Python.Runtime;

public class chuj : MonoBehaviour
{
    async void Start()
    {
        await Installer.SetupPython();
        Installer.TryInstallPip(); // Ensure pip is available
        Installer.PipInstallModule("mne");
        Installer.PipInstallModule("numpy");

        PythonEngine.Initialize();
        int dupa = 666;

        using (Py.GIL())
        {
            dynamic mne = Py.Import("mne");
            dynamic np = Py.Import("numpy");
            dynamic mne_io = Py.Import("mne.io");

            int sfreq = 1000; // Sampling frequency
            int n_samples = 10000; // 10 seconds
            dynamic times = np.linspace(0, 10, n_samples);

            dynamic frequency = 10;
            dynamic data = np.sin(np.multiply(62.8, times)); // 10 Hz sine wave

            dynamic ch_names = new PyList(new PyObject[] { new PyString("EEG") });

            dynamic info = mne.create_info(ch_names: ch_names, sfreq: sfreq, ch_types: new PyList(new PyObject[] { new PyString("eeg") }));

            dynamic raw = mne_io.RawArray(data: np.array(data).reshape(1, n_samples), info: info);

            raw.filter(l_freq: 1, h_freq: 40); // Bandpass filter between 1 and 40 Hz

            dynamic filtered_data = raw.get_data();

            var dataArray = (double[])filtered_data[0].AsManagedObject(typeof(double[]));

            Debug.Log("Filtered Data:");
            Debug.Log(dupa);
            for (int i = 0; i < dataArray.Length; i++)
            {
                Debug.Log($"Data[{i}] = {dataArray[i]}");
            }
        }

        PythonEngine.Shutdown();
    }
}
