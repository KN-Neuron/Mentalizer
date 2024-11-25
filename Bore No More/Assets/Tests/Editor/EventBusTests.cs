using System.Collections;
using System.Collections.Generic;
using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;

public class EventBusTests
{
    public struct DataTestEvent : IEvent
    {
        public Matrix data;
        public DataTestEvent(Matrix data)
        {
            this.data = data;
        }
    }

    [SetUp]
    public void SetUp()
    {
        // Clear static state between tests
        var clearMethod = typeof(EventBus<DataTestEvent>).GetMethod("Clear",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.IsNotNull(clearMethod, "Method 'Clear' was not found via reflection.");
        clearMethod.Invoke(null, null);
    }

    [Test]
    public void Register_ShouldAddBinding()
    {
        var mockBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        Assert.DoesNotThrow(() => EventBus<DataTestEvent>.Register(mockBinding));
    }

    [Test]
    public void Raise_ShouldInvokeAllBindings()
    {
        bool invoked = false;
        var mockBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        mockBinding.OnEvent = _ => invoked = true;

        EventBus<DataTestEvent>.Register(mockBinding);

        EventBus<DataTestEvent>.Raise(new DataTestEvent());

        Assert.IsTrue(invoked);
    }

    [Test]
    public void Unregister_ShouldRemoveBinding()
    {
        bool invoked = false;
        var mockBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        mockBinding.OnEvent = _ => invoked = true;
        EventBus<DataTestEvent>.Register(mockBinding);
        EventBus<DataTestEvent>.Unregister(mockBinding);

        EventBus<DataTestEvent>.Raise(new DataTestEvent());
        Assert.IsFalse(invoked);
    }

    [Test]
    public void Clear_ShouldRemoveAllBindings()
    {
        var mockBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        EventBus<DataTestEvent>.Register(mockBinding);

        var clearMethod = typeof(EventBus<DataTestEvent>).GetMethod("Clear",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.IsNotNull(clearMethod, "Method 'Clear' was not found via reflection.");

        clearMethod.Invoke(null, null);

        EventBus<DataTestEvent>.Raise(new DataTestEvent());
        mockBinding.OnEvent.DidNotReceive().Invoke(Arg.Any<DataTestEvent>());
    }

    [Test]
    public void Raise_WithMultipleBindings_ShouldInvokeAllBindings()
    {
        bool firstInvoked = false, secondInvoked = false;

        var firstBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        var secondBinding = Substitute.For<IEventBinding<DataTestEvent>>();

        firstBinding.OnEvent = _ => firstInvoked = true;
        secondBinding.OnEvent = _ => secondInvoked = true;

        EventBus<DataTestEvent>.Register(firstBinding);
        EventBus<DataTestEvent>.Register(secondBinding);

        EventBus<DataTestEvent>.Raise(new DataTestEvent());

        Assert.IsTrue(firstInvoked);
        Assert.IsTrue(secondInvoked);
    }

    [Test]
    public void Raise_WithNoBindings_ShouldNotThrow()
    {
        Assert.DoesNotThrow(() => EventBus<DataTestEvent>.Raise(new DataTestEvent()));
    }

    [Test]
    public void Register_SameBindingTwice_ShouldNotDuplicateInvocation()
    {
        int invocationCount = 0;

        var mockBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        mockBinding.OnEvent = _ => invocationCount++;

        EventBus<DataTestEvent>.Register(mockBinding);
        EventBus<DataTestEvent>.Register(mockBinding);

        EventBus<DataTestEvent>.Raise(new DataTestEvent());

        Assert.AreEqual(1, invocationCount);
    }

    [Test]
    public void Unregister_NonexistentBinding_ShouldNotThrow()
    {
        var mockBinding = Substitute.For<IEventBinding<DataTestEvent>>();

        Assert.DoesNotThrow(() => EventBus<DataTestEvent>.Unregister(mockBinding));
    }

    [Test]
    public void Raise_AfterUnregisteringOneBinding_ShouldOnlyInvokeRemainingBindings()
    {
        bool firstInvoked = false, secondInvoked = false;

        var firstBinding = Substitute.For<IEventBinding<DataTestEvent>>();
        var secondBinding = Substitute.For<IEventBinding<DataTestEvent>>();

        firstBinding.OnEvent = _ => firstInvoked = true;
        secondBinding.OnEvent = _ => secondInvoked = true;

        EventBus<DataTestEvent>.Register(firstBinding);
        EventBus<DataTestEvent>.Register(secondBinding);

        // Unregister the first binding
        EventBus<DataTestEvent>.Unregister(firstBinding);

        // Raise the event
        EventBus<DataTestEvent>.Raise(new DataTestEvent());

        Assert.IsFalse(firstInvoked);
        Assert.IsTrue(secondInvoked);
    }
}
