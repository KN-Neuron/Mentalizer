using System;
using Local.BNMManager.DataBus;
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
            TensorOrOtherDict tensorOrOtherDict = new TensorOrOtherDict();
            EventBus<DataReceivedEvent>.Raise(new DataReceivedEvent(tensorOrOtherDict.dataExample));
            return tensorOrOtherDict;
        }
    }
}