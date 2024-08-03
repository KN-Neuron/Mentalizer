using Unity.VisualScripting;

namespace Local.BNMManager.Device.Streamers
{
    public interface IStreamer
    {
        public void Bind(string ip, int port);
        public void StartCollecting();
        public void StopCollecting();
        public TensorOrOtherDict Flush();
    }

    public class TensorOrOtherDict
    {

        public string dataExample = "default";
    }
}