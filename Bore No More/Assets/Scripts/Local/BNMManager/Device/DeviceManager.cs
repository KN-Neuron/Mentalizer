using Local.BNMManager.Device.Streamers;
using SO.Device;
using UnityEngine;

namespace Local.BNMManager.Device
{
    public class DeviceManager : MonoBehaviour
    {
        public DeviceConfig deviceConfig;
        private IStreamer _streamer;

        private void Start()
        {
            _streamer = StreamerFactory.CreateStreamer(deviceConfig.streamerType);
            _streamer.Bind(deviceConfig.ipAddress, deviceConfig.port);
            _streamer.StartCollecting();
        }

        private void Update()
        {
        }
    }
}