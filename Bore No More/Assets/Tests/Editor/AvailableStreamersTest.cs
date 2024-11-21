using System.Collections;
using System.Collections.Generic;
using Local.BNMManager.Device.Streamers;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class AvailableStreamersTest
{
    [Test]
    public void Streamers_ShouldContainExpectedTypes()
    {
        var streamers = AvailableStreamers.Streamers;
        Assert.Contains(typeof(UdpStreamer), streamers);
    }
}
