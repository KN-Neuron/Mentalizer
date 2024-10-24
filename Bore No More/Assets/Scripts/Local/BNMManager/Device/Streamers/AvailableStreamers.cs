using System;

namespace Local.BNMManager.Device.Streamers
{
    public static class AvailableStreamers
    {
        public static Type[] Streamers { get; } ={
            typeof(UdpStreamer),
            typeof(IStreamer) //to delete later, i dont think that interface should be available to choose from in manager
        };
    }
}