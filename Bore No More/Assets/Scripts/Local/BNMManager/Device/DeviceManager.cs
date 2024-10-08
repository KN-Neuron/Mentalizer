using Local.BNMManager.DataBus;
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
            /*throw new System.NotImplementedException();*/
        }

        public void Init()
        {
            _streamer = StreamerFactory.CreateStreamer(deviceConfig.streamerType);
            _streamer.Bind(deviceConfig.ipAddress, deviceConfig.port);
            _streamer.StartCollecting();
        }

        public void Load(IConfig config)
        {
            if (config != null)
            {
                deviceConfig = config as DeviceConfig;
                Debug.Log("Device config loaded");
            }
        }

        private void Update()
        {
            if (_streamer == null) return;

            var newData = _streamer.Flush();
            if (newData == null) return;

            EventBus<DataReceivedEvent>.Raise(
                new DataReceivedEvent(
                    new Matrix() { data = newData }
                ));
        }

        public void StopCollecting()
        {
            _streamer.StopCollecting();
        }
    }
}