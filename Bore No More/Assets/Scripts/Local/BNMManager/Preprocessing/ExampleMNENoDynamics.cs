using System.Threading.Tasks;
using UnityEngine;
using Python.Included;
using Python.Runtime;

public class chuj : MonoBehaviour
{
    async void Start()
    {
        // Initialize Python environment
        await Installer.SetupPython();
        Installer.TryInstallPip(); // Ensure pip is available
        Installer.PipInstallModule("mne");
        Installer.PipInstallModule("numpy");

        PythonEngine.Initialize();

        using (Py.GIL())
        {
            // Import necessary Python modules
            PyObject mne = Py.Import("mne");
            PyObject np = Py.Import("numpy");

            // Simulate EEG data: 10 seconds of data at 1000 Hz
            int sfreq = 1000; // Sampling frequency
            int n_samples = 10 * sfreq; // 10 seconds

            // Convert C# int to PyObject
            PyObject pySf = new PyInt(sfreq);
            PyObject pyN = new PyInt(n_samples);

            // Create time vector
            PyObject times = np.InvokeMethod("linspace", new PyObject[] { new PyInt(0), new PyInt(10), pyN });

            // Generate data
            PyObject pi = np.GetAttr("pi");
            PyObject sinFunc = np.GetAttr("sin");

            // Access numpy.random and generate random numbers
            PyObject npRandom = np.GetAttr("random");
            PyObject randnFunc = npRandom.GetAttr("randn");

            // Perform calculations
            PyObject ten = new PyFloat(10.0);
            PyObject timesTimesTen = np.InvokeMethod("__mul__", new PyObject[] { times, ten });
            PyObject sinWave = sinFunc.InvokeMethod("__call__", new PyObject[] { timesTimesTen });

            PyObject zeroPointFive = new PyFloat(0.5);
            PyObject noise = zeroPointFive.InvokeMethod("__mul__", new PyObject[] { randnFunc.InvokeMethod("__call__", new PyObject[] { pyN }) });
            PyObject data = sinWave.InvokeMethod("__add__", new PyObject[] { noise });

            // Create MNE Info structure
            PyObject chNames = new PyList(new PyObject[] { new PyString("EEG") });
            PyObject chTypes = new PyList(new PyObject[] { new PyString("eeg") });
            PyObject info = mne.InvokeMethod("create_info", new PyObject[] { chNames, pySf, chTypes });

            // Create MNE Raw object
            PyObject raw = mne.InvokeMethod("io.RawArray", new PyObject[] { data, info });

            // Apply a bandpass filter
            raw.InvokeMethod("filter", new PyObject[] { new PyFloat(1.0), new PyFloat(40.0) });

            // Retrieve filtered data
            PyObject filteredData = raw.InvokeMethod("get_data");

            // Output results to Unity Console
            Debug.Log("Filtered Data:");
            PyObject dataArray = filteredData.InvokeMethod("tolist");
            foreach (PyObject item in dataArray.As<PyList>())
            {
                Debug.Log($"Data = {item.ToString()}");
            }
        }

        PythonEngine.Shutdown();
    }
}
