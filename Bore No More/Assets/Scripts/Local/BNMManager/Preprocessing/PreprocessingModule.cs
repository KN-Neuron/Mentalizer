using System.Threading.Tasks;
using UnityEngine;
using Python.Included;
using Python.Runtime;
using Local.BNMManager.Preprocessing;

public class PreprocessingModule : MonoBehaviour
{
    async void Start()
    {
        await Installer.SetupPython();
        Installer.TryInstallPip(); // Ensure pip is available
        Installer.PipInstallModule("mne");
        Installer.PipInstallModule("numpy");

        PythonEngine.Initialize();

        using (Py.GIL())
        {
            dynamic np = Py.Import("numpy");

            // Example sine wave parameters
            int sfreq = 250; // Sampling frequency
            int n_samples = 10000; // 10 seconds
            dynamic times = np.linspace(0, 10, n_samples);
            dynamic data = np.sin(np.multiply(2 * Mathf.PI * 10, times)); // 10 Hz sine wave

            // Create and configure preprocessing pipeline
            PreprocessingPipeline pipeline = new PreprocessingPipeline();

            // Add different effects to the pipeline
            pipeline.ppEffects.Add(new FilterEffect());
            pipeline.ppEffects.Add(new NotchFilterEffect());
            pipeline.ppEffects.Add(new DownsampleEffect());

            // Run the preprocessing pipeline
            var processedData = pipeline.RunPipeline(data, sfreq);

            var dataArray = (double[])processedData[0].AsManagedObject(typeof(double[]));

            // Output the processed data to the console
            Debug.Log("Processed Data:");
            for (int i = 0; i < dataArray.Length; i++)
            {
                Debug.Log($"Data[{i}] = {dataArray[i]}");
            }
        }

        PythonEngine.Shutdown();
    }
}
