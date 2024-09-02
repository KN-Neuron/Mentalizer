using Local.BNMManager.DataBus;
using UnityEngine;

public class TestowySluchacz : MonoBehaviour
{
    private EventBinding<DataReceivedEventTest> _dataReceivedBinding;

    private void OnEnable()
    {
        // Create an event binding and register it with the EventBus
        _dataReceivedBinding = new EventBinding<DataReceivedEventTest>(OnDataReceived);
        EventBus<DataReceivedEventTest>.Register(_dataReceivedBinding);
    }

    private void OnDisable()
    {
        // Unregister the event binding when the component is disabled
        EventBus<DataReceivedEventTest>.Unregister(_dataReceivedBinding);
    }

    private void OnDestroy()
    {
        // Clean up the event binding when the component is destroyed
        EventBus<DataReceivedEventTest>.Unregister(_dataReceivedBinding);
    }

    private void OnDataReceived(DataReceivedEventTest dataReceivedEvent)
    {
        // Handle the received data here
        Debug.Log("Data received: " + dataReceivedEvent.data);
        // You can process the data here as needed
    }
}

