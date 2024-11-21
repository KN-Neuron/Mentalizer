using Local.BNMManager.DataBus;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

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
        // Create a new Matrix instance
        Matrix fakeMatrix = new Matrix("TestMatrix", "TestData");

        // Simulate adding multiple rows of data (float arrays)
        List<float[]> fakeData = new List<float[]>();
        fakeData.Add(new float[] { 1.0f, 2.0f, 3.0f });

        // Add rows to Matrix's data property
        foreach (var row in fakeData)
        {
            fakeMatrix.AddRow(row);
        }

        // Log data to make sure it's correct
        Debug.Log("Matrix Name: " + fakeMatrix.name);
        foreach (var row in fakeMatrix.data)
        {
            Debug.Log("Row: " + string.Join(", ", row));
        }

        // Raise the event with the created Matrix
        EventBus<DataReceivedEvent>.Raise(new DataReceivedEvent(fakeMatrix));
    }
}