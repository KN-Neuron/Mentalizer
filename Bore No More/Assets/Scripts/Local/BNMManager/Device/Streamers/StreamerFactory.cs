namespace Local.BNMManager.Device.Streamers
{
    public enum StreamerType
    {
        UDP
    }

    public static class StreamerFactory
    {
        public static IStreamer CreateStreamer(StreamerType streamerType)
        {
            switch (streamerType)
            {
                case StreamerType.UDP:
                    return new UdpStreamer();
                default:
                    return null;
            }
        }
    }
}