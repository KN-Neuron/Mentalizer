using Local.BNMManager.DataBus;
using Local.BNMManager.Device.Streamers;
using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    public Button myButton;

    void Start()
    {
        // Attach the OnButtonClick method to the button's onClick event
        myButton.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        // Simulate receiving data and raise the event
        TensorOrOtherDict fakeData = new TensorOrOtherDict(); // Replace this with actual data if needed
        EventBus<DataReceivedEventTest>.Raise(new DataReceivedEventTest(fakeData.dataTest));
    }
}