using Python.Runtime;

namespace Local.BNMManager.Preprocessing
{
    [System.Serializable]
    public class FFTMagnitudeEffect : PPEffect
    {
        public FFTMagnitudeEffect()
        {
            preprocessingType = PreprocessingType.FFTMagnitude;
            preprocessingMethod = FFTMagnitudeData;
        }

        private dynamic FFTMagnitudeData(dynamic data, dynamic options)
        {
            using (Py.GIL())
            {
                dynamic np = Py.Import("numpy");

                dynamic fft_data = np.fft.fft(data);

                return np.abs(fft_data);
            }
        }
    }
}
