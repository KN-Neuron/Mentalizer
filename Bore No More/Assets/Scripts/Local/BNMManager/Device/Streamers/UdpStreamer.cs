using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Local.BNMManager.Device.Streamers.utils;
using SO.Device;
using UnityEngine;

namespace Local.BNMManager.Device.Streamers
{
    public class UdpStreamer : IStreamer
    {
        private int _bufferSize = 1024;
        private char _separator = ',';
        private Format _format; // TODO: Leverage this enum to handle different data formats

        private FreezableList<float[]> _newData = new();
        private Socket _socket;
        private Thread _receiverThread;
        private bool _isCollecting;

        public void Bind(string ip, int port)
        {
            if (_socket != null) return;
            var ipEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            _socket = CreateSocket();
            _socket.Bind(ipEndPoint);
            Debug.Log($"Listening on {ip}:{port}");
            _isCollecting = true;
        }

        protected virtual Socket CreateSocket()
        {
            return new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        }
        private void ReceiveCallback(bool verbose)
        {
            try
            {
                byte[] receivedBytes = new byte[_bufferSize];

                while (_isCollecting)
                {
                    if (!_socket.Poll(1000, SelectMode.SelectRead))
                    {
                        continue;
                    }

                    int numberOfBytesReceived = _socket.Receive(receivedBytes);

                    if (verbose) Debug.Log($"Received {numberOfBytesReceived} bytes");

                    if (numberOfBytesReceived > 0)
                    {
                        byte[] messageByte = new byte[numberOfBytesReceived];
                        Array.Copy(receivedBytes, messageByte, numberOfBytesReceived);
                        var numbersStr = System.Text.Encoding.ASCII.GetString(messageByte);

                        if (verbose) Debug.Log($"Raw data: \n{numbersStr}");

                        float[] receivedFloats = MessageParser.ParseRow(numbersStr, _separator);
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

        public List<float[]> Flush()
        {
            return Flusher<float[]>.Flush(_newData);
        }

        public void Load(DeviceConfig config)
        {
           _bufferSize = config.bytesBufferSize;
           _separator = config.delimiter;
           _format = config.format;
        }
    }
}