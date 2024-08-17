
# Documentation: Implementing a Custom Event, Binding, and Listener in the DataBus System

This guide will walk you through the process of creating a custom event, setting up a binding, and assigning a listener in the DataBus system. By the end of this tutorial, you will be able to implement a scenario similar to the `TestowySluchacz` example.

## Step 1: Create a Custom Event

First, you need to define an event that will be used in your system. Events in the DataBus system are simple structs that implement the `IEvent` interface.

1. **Create a New Struct for Your Event**:
    - Define a struct that holds the data you want to pass with the event.

    ```csharp
    using DataBus;

    // Define a new event struct that implements IEvent
    public struct MyCustomEvent : IEvent
    {
        public int SomeValue { get; }

        public MyCustomEvent(int value)
        {
            SomeValue = value;
        }
    }
    ```

## Step 2: Set Up an Event Binding

Next, create an event binding that will connect your event with a listener. The binding is responsible for handling the event when it is raised.

1. **Create the Event Binding**:
    - Create an instance of `EventBinding` and specify the action that should occur when the event is received.

    ```csharp
    using DataBus;
    using UnityEngine;

    public class MyComponent : MonoBehaviour
    {
        private EventBinding<MyCustomEvent> myEventBinding;

        private void OnEnable()
        {
            // Set up the event binding with the action to take when the event is raised
            myEventBinding = new EventBinding<MyCustomEvent>(OnMyCustomEventReceived);
            
            // Register the binding with the EventBus
            EventBus<MyCustomEvent>.Register(myEventBinding);
        }

        private void OnDisable()
        {
            // Unregister the binding when the component is disabled
            EventBus<MyCustomEvent>.Unregister(myEventBinding);
        }

        private void OnMyCustomEventReceived(MyCustomEvent myEvent)
        {
            // Handle the event when it is received
            Debug.Log("Received MyCustomEvent with value: " + myEvent.SomeValue);
        }
    }
    ```

## Step 3: Raising the Event

Now that you have defined your event and set up a binding, the next step is to raise the event when certain conditions are met in your application.

1. **Raise the Event**:
    - Use the `EventBus` to raise the event from anywhere in your code.

    ```csharp
    using DataBus;
    using UnityEngine;

    public class MyEventRaiser : MonoBehaviour
    {
        public void TriggerEvent()
        {
            // Create an instance of the event with the necessary data
            MyCustomEvent myEvent = new MyCustomEvent(42);
            
            // Raise the event using the EventBus
            EventBus<MyCustomEvent>.Raise(myEvent);
        }
    }
    ```

## Step 4: Connecting the Event Raiser to a UI Button (Optional)

If you want to trigger the event via a UI button in Unity, you can set up a simple script to handle the button click.

1. **Create a ButtonHandler Script**:
    - This script will connect a UI button to the event-raising function.

    ```csharp
    using UnityEngine;
    using UnityEngine.UI;

    public class ButtonHandler : MonoBehaviour
    {
        public Button triggerButton;
        private MyEventRaiser eventRaiser;

        void Start()
        {
            // Find the MyEventRaiser component
            eventRaiser = FindObjectOfType<MyEventRaiser>();

            // Set up the button to trigger the event on click
            triggerButton.onClick.AddListener(() =>
            {
                eventRaiser.TriggerEvent();
            });
        }
    }
    ```

2. **Connect the Button in the Unity Editor**:
    - Attach the `ButtonHandler` script to your UI button object.
    - Drag the button into the `triggerButton` field in the Inspector.

## Step 5: Testing the Setup

Finally, test your implementation:

1. **Run the Scene**:
    - Start the scene in Unity.
    - Trigger the event by clicking the button (if you set one up) or by calling `TriggerEvent()` through any other means.

2. **Observe the Output**:
    - Check the Unity Console to see if the `MyCustomEvent` was received by the listener, and the expected output is logged.

## Summary

In this guide, you learned how to:

- **Define a custom event** by creating a struct that implements `IEvent`.
- **Set up an event binding** to handle the event when it's raised.
- **Raise the event** using the `EventBus` from anywhere in your application.
- **(Optional) Trigger the event via a UI button**.

This structured approach allows you to decouple components and ensure that your system is responsive to events in a clean, manageable way.
