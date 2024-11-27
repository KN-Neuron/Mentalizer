using System.Collections.Generic;
using SO.Device;

namespace Local.BNMManager.Device.Streamers
{
    public interface IStreamer
    {
        public void Bind(string ip, int port);
        public void StartCollecting(bool verbose=false);
        public void StopCollecting();
        public List<float[]> Flush();
        
        public void Load(DeviceConfig config);
    }

 

}