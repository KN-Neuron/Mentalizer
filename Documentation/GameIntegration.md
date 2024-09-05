# Game Integration Module Documentation

## Overview
The Game Integration Module (GameM) is responsible for managing gameplay-related events within the "Bore no more" project. This module facilitates the dynamic adaptation of the game environment based on classified data from the system. It handles event creation, condition checking, event triggering, and listener notifications, ensuring that the game responds appropriately to the user's state.

## Key Classes and Interfaces

### `Condition`
- **Purpose**: Represents a condition that needs to be met for an event to trigger.
- **Attributes**:
  - `Enums.Criteria criteria`: The type of comparison to be made (e.g., GreaterThan, LessThan, Equal).
  - `float value`: The value against which the new data is compared.
- **Methods**:
  - `bool Check(float newValue)`: Evaluates the condition against the provided `newValue` and returns `true` if the condition is met, otherwise returns `false`.

### `Publisher<TEventType, TEventData>`
- **Purpose**: Manages event listeners and triggers events when certain conditions are met.
- **Attributes**:
  - `Dictionary<TEventType, List<Action<TEventData>>> _eventListeners`: Stores event listeners for each event type.
- **Methods**:
  - `void Subscribe(TEventType eventType, Action<TEventData> listener)`: Registers a listener for a specific event type.
  - `void Unsubscribe(TEventType eventType, Action<TEventData> listener)`: Removes a listener from a specific event type.
  - `void TriggerEvent(TEventType eventType, TEventData eventData)`: Triggers an event, notifying all registered listeners.

### `GameManager`
- **Purpose**: Manages game events, including loading configurations, checking conditions, triggering events, and managing listeners.
- **Attributes**:
  - `GameIntegrationConfig _gameIntegrationConfig`: Configuration data for the game integration.
  - `Publisher<string, EventPackage> _eventPublisher`: Publisher responsible for managing and triggering events.
  - `Dictionary<string, Event> _events`: Stores game events by name.
- **Methods**:
  - `void Bind()`: Prepares the GameManager to interact with other system components.
  - `void Init()`: Initializes the GameManager with the necessary data and settings.
  - `void Load(IConfig config)`: Loads the game integration configuration and initializes events.
  - `void CheckConditions(float newValue, string eventName)`: Checks whether the specified event's conditions are met with the new value.
  - `void RegisterListener(string eventName, IGameMListener listener)`: Registers a listener for a specific event.
  - `void UnregisterListener(string eventName, IGameMListener listener)`: Unregisters a listener from a specific event.
  - `void TriggerEvent(string eventName, float currentValue)`: Triggers a specified event based on the current value.
  - `void TriggerEvent<T>(string eventName, float currentValue, T additionalData)`: Triggers an event with additional data.

### `Event`
- **Purpose**: Represents a game event that can be triggered when specific conditions are met.
- **Attributes**:
  - `string Name`: The name of the event.
  - `Condition Condition`: The condition that needs to be satisfied for the event to trigger.
  - `bool isContinous`: Indicates whether the event can trigger continuously.
  - `bool hasTriggered`: Tracks whether the event has been triggered.
  - `float lastTriggeredTime`: The last time the event was triggered.
  - `float triggerCooldown`: The cooldown period before the event can be triggered again.
- **Methods**:
  - `void Reset()`: Resets the event's state, allowing it to be triggered again.
  - `bool ConditionMet(float value)`: Checks if the event's condition is met with the provided value.
  - `bool CanTrigger(float currentTime)`: Determines if the event can be triggered based on the current time and cooldown period.

### `IGameMListener`
- **Purpose**: Interface for game event listeners that respond when an event is triggered.
- **Methods**:
  - `void OnEventTriggered(string eventName, EventPackage eventState)`: Called when a subscribed event is triggered.

### `EventPackage` and `EventPackage<T>`
- **Purpose**: Encapsulates event data to be passed to listeners when an event is triggered.
- **Attributes**:
  - `string EventName`: The name of the event.
  - `float CurrentValue`: The value associated with the event.
  - `T AdditionalData` (in `EventPackage<T>`): Optional additional data relevant to the event.
- **Constructors**:
  - `EventPackage(string eventName, float currentValue)`: Initializes an event package with the event name and current value.
  - `EventPackage(string eventName, float currentValue, T additionalData)`: Initializes an event package with the event name, current value, and additional data.

## Example Usage

```csharp
public class GameEventListenerTest : MonoBehaviour, IGameMListener
{
    private void Start()
    {
        BNMManager.Instance.RegisterToEvent("BORING GAME", this);
    }

    private void OnDestroy()
    {
        BNMManager.Instance.UnregisterFromEvent("BORING GAME", this);
    }

    public void OnEventTriggered(string eventName, EventPackage eventState)
    {
        Debug.Log($"Event {eventName} triggered with value {eventState.CurrentValue}");
    }
}