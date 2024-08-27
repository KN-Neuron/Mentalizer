namespace Local.BNMManager.Device.Streamers
{
    public interface IStreamer
    {
        public void Bind(string ip, int port);
        public void StartCollecting(bool verbose=false);
        public void StopCollecting();
        public TensorOrOtherDict Flush();
    }

    public class TensorOrOtherDict
    {
    }
}