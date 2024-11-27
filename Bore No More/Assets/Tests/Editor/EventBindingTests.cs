using System.Collections;
using System.Collections.Generic;
using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static EventBusTests;

public class EventBindingTests
{
    [Test]
    public void OnEvent_ShouldInvokeProvidedAction()
    {
        bool invoked = false;
        var binding = new EventBinding<DataTestEvent>(e => invoked = true);

        binding.OnEvent.Invoke(new DataTestEvent());

        Assert.IsTrue(invoked);
    }

    [Test]
    public void OnEventNoArgs_ShouldInvokeProvidedAction()
    {
        bool invoked = false;
        var binding = new EventBinding<DataTestEvent>(() => invoked = true);

        binding.OnEventNoArgs.Invoke();

        Assert.IsTrue(invoked);
    }

    [Test]
    public void Add_ShouldAppendListeners()
    {
        int callCount = 0;
        var binding = new EventBinding<DataTestEvent>(e => callCount++);

        binding.Add(e => callCount++);

        binding.OnEvent.Invoke(new DataTestEvent());

        Assert.AreEqual(2, callCount);
    }
}