using Local.BNMManager.Device.Streamers;
using SO.Device;
using UnityEngine;

namespace Local.BNMManager.Device
{
    public class DeviceManager : MonoBehaviour, ISubManager
    {
        public DeviceConfig deviceConfig;
        private IStreamer _streamer;

        public void Bind()
        {
            throw new System.NotImplementedException();
        }

        public void Init()
        {
            throw new System.NotImplementedException();
        }

        public void Load(IConfig config)
        {
            throw new System.NotImplementedException();
        }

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