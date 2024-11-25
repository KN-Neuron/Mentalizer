using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static EventBusTests;


public class PredefinedAssemblyUtilTests
{
    public struct EventToCheck : IEvent
    {
        public string Name { get; set; }
    }
    [Test]
    public void GetTypes_ShouldReturnTypesImplementingInterface()
    {
        
        var results = PredefinedAssemblyUtil.GetTypes(typeof(IEvent));

        Assert.Contains(typeof(DataReceivedEvent), results);
        Assert.Contains(typeof(DataTestEvent), results);
        Assert.Contains(typeof(EventToCheck), results);
    }
}


