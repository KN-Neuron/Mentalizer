using System;
using Local.BNMManager.DataBus;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Local.BNMManager.Device.Streamers.utils;
using UnityEngine;

namespace Local.BNMManager.Device.Streamers
{
    [Serializable]
    public class UdpStreamer : IStreamer
    {
        public int bufferSize = 1024;
        public char separator = ',';
        
        private List<float[]> _newData = new();
        private Socket _socket;
        private Thread _receiverThread;
        private bool _isCollecting;

        public void Bind(string ip, int port)
        {
            if (_socket != null) return;
            var ipEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _socket.Bind(ipEndPoint);
            Debug.Log($"Listening on {ip}:{port}");
            _isCollecting = true;
        }


        private void ReceiveCallback(bool verbose)
        {
            try
            {
                byte[] receivedBytes = new byte[bufferSize];

                while (_isCollecting)
                {
                    int numberOfBytesReceived = _socket.Receive(receivedBytes);

                    if (verbose) Debug.Log($"Received {numberOfBytesReceived} bytes");

                    if (numberOfBytesReceived > 0)
                    {
                        byte[] messageByte = new byte[numberOfBytesReceived];
                        Array.Copy(receivedBytes, messageByte, numberOfBytesReceived);
                        var numbersStr = System.Text.Encoding.ASCII.GetString(messageByte);

                        if (verbose) Debug.Log($"Raw data: \n{numbersStr}");

                        float[] receivedFloats = MessageParser.ParseRow(numbersStr, separator);
                        Debug.Log($"Found: {receivedFloats.Length} floats");
                        
                        if (receivedFloats.Length > 0)
                        {
                            _newData.Add(receivedFloats);
                        }
                    }
                }
            }
            catch (ThreadAbortException)
            {
                Debug.LogWarning("UDP streamer thread aborted");
            }
            catch (Exception e)
            {
                Debug.LogError($"Error during UDP data acquisition: {e.Message}");
            }
        }

        public void StartCollecting(bool verbose = false)
        {
            if (_socket == null)
            {
                Debug.LogError("Socket is not bound");
                return;
            }

            _receiverThread = new Thread(() => ReceiveCallback(verbose));
            _receiverThread.Start();
        }

        public void StopCollecting()
        {
            Debug.Log("Stopping UDP data acquisition");
            _isCollecting = false;
            _receiverThread?.Join();
            _socket?.Close();
            _socket = null;
        }

        private void OnApplicationQuit()
        {
            StopCollecting();
        }

        public void Flush()
        {
            Matrix data = new()
            {
                // Add the collected data to the TensorOrOtherDict or another suitable structure
                data = _newData,
                name = "BORING AH GAME"
            };

            // Raise the event on the DataBus
            EventBus<DataReceivedEvent>.Raise(new DataReceivedEvent(data));
            EventBus<DataClassifiedEvent>.Raise(new DataClassifiedEvent(data));

            // Clear the collected data after flushing
            _newData.Clear();
        }
    }
}