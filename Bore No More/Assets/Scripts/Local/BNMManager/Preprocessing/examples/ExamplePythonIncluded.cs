using System.Threading.Tasks;
using UnityEngine;
using Python.Included;
using Python.Runtime;

public class ExamplePythonIncluded : MonoBehaviour
{
    async void Start()
    {
        await Installer.SetupPython();
        Installer.TryInstallPip(); // this has to be without await! Don't listen to VS warning!
        Installer.PipInstallModule("mne");
        Installer.PipInstallModule("numpy");


        PythonEngine.Initialize();

        using (Py.GIL())
        {
            PyObject mneModule = Py.Import("mne");

            PyObject mneVersion = mneModule.GetAttr("__version__");

            Debug.Log("MNE version: " + mneVersion.ToString());
        }

        PythonEngine.Shutdown();
    }
}
