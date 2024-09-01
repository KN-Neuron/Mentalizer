using System.Collections.Generic;
using Unity.VisualScripting;

namespace Local.BNMManager.Device.Streamers
{
    public interface IStreamer
    {
        public void Bind(string ip, int port);
        public void StartCollecting(bool verbose=false);
        public void StopCollecting();
        public void Flush();
    }

 
    public class Matrix
    {
        public string dataTest = "default";

        public List<float[]> data = new List<float[]>(); // Or other needed type of data structure
    }
}