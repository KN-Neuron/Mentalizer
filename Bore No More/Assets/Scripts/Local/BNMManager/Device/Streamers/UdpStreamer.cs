using System;

namespace Local.BNMManager.Device.Streamers
{
    [Serializable]
    public class UdpStreamer : IStreamer
    {
        public void Bind(string ip, int port)
        {
            throw new NotImplementedException();
        }

        public void StartCollecting()
        {
            throw new NotImplementedException();
        }

        public void StopCollecting()
        {
            throw new NotImplementedException();
        }

        public TensorOrOtherDict Flush()
        {
            throw new NotImplementedException();
        }
    }
}