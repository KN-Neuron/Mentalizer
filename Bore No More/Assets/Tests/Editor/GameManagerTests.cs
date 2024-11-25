using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using SO.GameIntegration;
using Local.BNMManager.Game;
using Local.BNMManager.Game.Enums;
using Local.BNMManager.DataBus;
using UnityEngine.TestTools;
using Event = Local.BNMManager.Game.Event;

[TestFixture]
public class GameManagerTests
{
    private GameManager _gameManager;
    private GameIntegrationConfig _gameIntegrationConfig;

    [SetUp]
    public void SetUp()
    {
        var gameObject = new GameObject();
        _gameManager = gameObject.AddComponent<GameManager>();

        _gameIntegrationConfig = ScriptableObject.CreateInstance<GameIntegrationConfig>();
        _gameIntegrationConfig.events = new List<Event>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_gameManager.gameObject);
        Object.DestroyImmediate(_gameIntegrationConfig);
    }

    [Test]
    public void Load_InitializesEventsProperly()
    {
        var testEvent = new Event
        {
            Name = "TestEvent",
            Condition = new Condition { criteria = Criteria.GreaterThan, value = 10 },
            isContinous = false,
            triggerCooldown = 2f
        };
        _gameIntegrationConfig.events.Add(testEvent);

        _gameManager.Load(_gameIntegrationConfig);

        var eventField = typeof(GameManager).GetField("_events", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var eventsDict = (Dictionary<string, Event>)eventField.GetValue(_gameManager);
        Assert.IsTrue(eventsDict.ContainsKey("TestEvent"));
    }

    [Test]
    public void CheckConditions_LogsCorrectlyForMatchingData()
    {
        var data1 = new List<float[]> { new float[] { 1.0f, 2.0f }, new float[] { 3.0f, 4.0f } };
        var data2 = new List<float[]> { new float[] { 5.0f, 6.0f }, new float[] { 7.0f, 8.0f } };

        var dataEvent = new DataClassifiedEvent(new Matrix("BNM classifier") { data = data1});
        var otherEvent = new DataClassifiedEvent(new Matrix() { data = data2});

        LogAssert.Expect(LogType.Log, "Checking conditions");
        _gameManager.CheckConditions(dataEvent);

        LogAssert.Expect(LogType.Log, "Check different conditions");
        _gameManager.CheckConditions(otherEvent);
    }

    [Test]
    public void RegisterListener_AddsListenerCorrectly()
    {
        var mockListener = new MockGameMListener();
        string eventName = "TestEvent";

        _gameManager.RegisterListener(eventName, mockListener);

        var listenersField = typeof(GameManager).GetField("_listenerActions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var listenersDict = (Dictionary<IGameMListener, System.Action<EventPackage>>)listenersField.GetValue(_gameManager);
        Assert.IsTrue(listenersDict.ContainsKey(mockListener));
    }

    [Test]
    public void UnregisterListener_RemovesListenerCorrectly()
    {
        var mockListener = new MockGameMListener();
        string eventName = "TestEvent";

        _gameManager.RegisterListener(eventName, mockListener);

        _gameManager.UnregisterListener(eventName, mockListener);

        var listenersField = typeof(GameManager).GetField("_listenerActions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var listenersDict = (Dictionary<IGameMListener, System.Action<EventPackage>>)listenersField.GetValue(_gameManager);
        Assert.IsFalse(listenersDict.ContainsKey(mockListener));
    }

    [Test]
    public void TriggerEvent_CallsListenersForEvent()
    {
        var mockListener = new MockGameMListener();
        string eventName = "TestEvent";

        _gameManager.RegisterListener(eventName, mockListener);

        _gameManager.TriggerEvent(eventName, 42f);

        Assert.AreEqual("TestEvent", mockListener.LastEventName);
        Assert.AreEqual(42f, mockListener.LastEventPackage.CurrentValue);
    }
}

public class MockGameMListener : IGameMListener
{
    public string LastEventName { get; private set; }
    public EventPackage LastEventPackage { get; private set; }

    public void OnEventTriggered(string eventName, EventPackage eventState)
    {
        LastEventName = eventName;
        LastEventPackage = eventState;
    }
}

