using DataBus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DataBus;

public class TestowySluchacz : MonoBehaviour
{
    private EventBinding<DataReceivedEvent> dataReceivedBinding;

    private void OnEnable()
    {
        // Create an event binding and register it with the EventBus
        dataReceivedBinding = new EventBinding<DataReceivedEvent>(OnDataReceived);
        EventBus<DataReceivedEvent>.Register(dataReceivedBinding);
    }

    private void OnDisable()
    {
        // Unregister the event binding when the component is disabled
        EventBus<DataReceivedEvent>.Unregister(dataReceivedBinding);
    }

    private void OnDestroy()
    {
        // Clean up the event binding when the component is destroyed
        EventBus<DataReceivedEvent>.Unregister(dataReceivedBinding);
    }

    private void OnDataReceived(DataReceivedEvent dataReceivedEvent)
    {
        // Handle the received data here
        Debug.Log("Data received: " + dataReceivedEvent.data);
        // You can process the data here as needed
    }
}

