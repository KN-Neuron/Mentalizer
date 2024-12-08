using System;
using System.Collections.Generic;
using System.Linq;
using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using SO.Device;
using UnityEngine;
using Global.Utils.Arrays;
using Range = Global.Utils.Arrays.Range;

namespace Local.BNMManager.Device
{
    public class DeviceManager : MonoBehaviour, ISubManager
    {
        private DeviceConfig _config;
        private IStreamer _streamer;
        private int _activeColumnsNumber;
        private Range[] _columnRanges;
        
        public void Bind()
        {
        }

        public void Init()
        {
            _streamer.Bind(_config.ipAddress, _config.port);
            _streamer.StartCollecting();
            _activeColumnsNumber = _config.selectedDevice.columns.Count(column => column.isEnabled);
            int[] idsOfActiveColumns = _config.selectedDevice.columns
                .Select((element, index) => new { element.isEnabled, index }) 
                .Where(x => x.isEnabled) 
                .Select(x => x.index) 
                .ToArray();

            _columnRanges = ArrayRangeCopier<float>.CalculateRanges(idsOfActiveColumns);
        }

        public void Load(IConfig config)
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

        private List<float[]> _selectColumns(List<float[]> data)
        {
            for (int i = 0; i < data.Count; i++)
            {
                data[i] = ArrayRangeCopier<float>.CopyRanges(data[i], _columnRanges, _activeColumnsNumber);
            }
            return data;
        }
        private void Update()
        {
            if (_streamer == null) return;

            var newData = _streamer.Flush();
            if (newData == null) return;

            EventBus<DataReceivedEvent>.Raise(
                new DataReceivedEvent(
                    new Matrix() { data = _selectColumns(newData) }
                ));
        }

        public void StopCollecting()
        {
            _streamer.StopCollecting();
        }
    }
}