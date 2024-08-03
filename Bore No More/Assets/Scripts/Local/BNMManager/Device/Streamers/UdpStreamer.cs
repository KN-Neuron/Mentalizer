using DataBus;
using System;

namespace Local.BNMManager.Device.Streamers
{
    [Serializable]
    public class UdpStreamer : IStreamer
    {
        private IDataBus _dataBus;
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
            //_dataBus.NotifyDataReceived(data);
            throw new NotImplementedException();
        }
    }
}