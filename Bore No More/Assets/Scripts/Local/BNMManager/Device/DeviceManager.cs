using System;
using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using SO.Device;
using UnityEngine;
using System.Threading.Tasks;

namespace Local.BNMManager.Device
{
    public class DeviceManager : MonoBehaviour, ISubManager
    {
        private DeviceConfig _config;
        private IStreamer _streamer;

        public void Bind()
        {
        }

        public void Init()
        {
            _streamer.Bind(_config.ipAddress, _config.port);
            _streamer.StartCollecting();
        }

        public async Task Load(IConfig config)
        {
            _config = config as DeviceConfig;

            var streamerType = Type.GetType((_config!.streamerName));
            if (streamerType == null)
            {
                Debug.LogError($"Non-existing streamer: {_config.streamerName}");
                return;
            }
            _streamer = (IStreamer) Activator.CreateInstance(streamerType);
            _streamer.Load(_config);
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