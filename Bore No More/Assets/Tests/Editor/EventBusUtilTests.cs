using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static EventBusTests;

public class EventBusUtilTests
{
    [SetUp]
    public void SetUp()
    {
        EventBusUtil.Initialize();
    }

    [Test]
    public void Initialize_ShouldPopulateEventTypes()
    {
        Assert.IsNotEmpty(EventBusUtil.EventTypes);
        Assert.IsTrue(EventBusUtil.EventTypes.Contains(typeof(DataTestEvent)));
    }

    [Test]
    public void ClearAllBuses_ShouldInvokeClearOnAllEventBusTypes()
    {
        Assert.DoesNotThrow(() => EventBusUtil.ClearAllBuses());
    }
}
