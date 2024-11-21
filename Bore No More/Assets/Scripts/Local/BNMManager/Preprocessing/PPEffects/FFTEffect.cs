using System;
using Local.BNMManager.DataBus;
using Python.Runtime;
using UnityEngine;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    [System.Serializable]
    public class FFTEffect : PPEffect
    {
        public float sfreq;

        public override string ToString()
        {
            return $"{base.EffectName}: sfreq={sfreq}";
        }

        public FFTEffect()
        {
        }

        public override Tuple<Matrix, bool> ProcessData(Matrix dataMatrix)
        {
            dynamic data = dataMatrix.data;
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");

                // Convert data to numpy array and reshape for FFT
                data = np.array(data).reshape(1, data.shape[1]);

                // Perform FFT
                dynamic fft_data = np.fft.fft(data);

                // Calculate frequencies associated with the FFT output
                dynamic freqs = np.fft.fftfreq(data.shape[1], 1.0 / sfreq);

                // Keep only the real part (magnitude spectrum) for further processing
                fft_data = np.abs(fft_data);

                // Define the Nyquist limit for slicing
                int nyquistIndex = (int)(data.shape[1] / 2);

                // Use np.s_ to create slices explicitly
                dynamic row_slice = np.s_[0]; // Slices the first row
                dynamic col_slice = np.s_[0, nyquistIndex]; // Slices up to the Nyquist index in columns

                // Slice fft_data to only include up to the Nyquist frequency
                fft_data = fft_data[row_slice, col_slice];

                // Slice freqs up to the Nyquist frequency
                dynamic freqs_slice = np.s_[0, nyquistIndex];
                freqs = freqs[freqs_slice];

                dataMatrix.data = fft_data;
            }
            Debug.Log("FFTEffect - FFT applied to data");
            return new Tuple<Matrix, bool>(dataMatrix, true);
        }
    }
}
