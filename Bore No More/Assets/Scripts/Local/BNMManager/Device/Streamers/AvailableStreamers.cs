using System;

namespace Local.BNMManager.Device.Streamers
{
    public static class AvailableStreamers
    {
        public static Type[] Streamers { get; } ={
            typeof(UdpStreamer),
            typeof(IStreamer)
        };
    }
}