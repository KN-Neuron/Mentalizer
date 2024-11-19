using NUnit.Framework;
using Local.BNMManager.Device.Streamers;
using System.Net.Sockets;
using System;
using NSubstitute;
using System.Threading;
using System.Text;

public class UdpStreamerTests
{
    
    private UdpStreamer _udpStreamer;
    private string _testIp = "127.0.0.1";
    private int _testPort = 12345;

    [SetUp]
    public void Setup()
    {
        _udpStreamer = new UdpStreamer();
    }

    [Test]
    public void Bind_ShouldBindToCorrectIPAndPort()
    {
        Assert.DoesNotThrow(() => _udpStreamer.Bind(_testIp, _testPort));
    }

    [Test]
    public void StartCollecting_ShouldStartThread()
    {
        _udpStreamer.Bind(_testIp, _testPort);
        Assert.DoesNotThrow(() => _udpStreamer.StartCollecting());
    }

    [Test]
    public void StopCollecting_ShouldStopThreadAndCloseSocket()
    {
        _udpStreamer.Bind(_testIp, _testPort);
        _udpStreamer.StartCollecting();
        Assert.DoesNotThrow(() => _udpStreamer.StopCollecting());
    }

    [Test]
    public void ReceiveCallback_ShouldAppendData_WhenDataIsReceived()
    {
        _udpStreamer.Bind(_testIp, _testPort);
        string dataToSend = "1.23,4.56,7.89"; 
        byte[] byteData = Encoding.ASCII.GetBytes(dataToSend);

        _udpStreamer.StartCollecting(); 

        using (var client = new UdpClient())
        {
            client.Send(byteData, byteData.Length, _testIp, _testPort);
        }

        Thread.Sleep(1000); 

        var flushedData = _udpStreamer.Flush();

        Assert.AreEqual(1, flushedData.Count, "Data was not received or appended correctly.");
        Assert.AreEqual(3, flushedData[0].Length, "The number of elements in the received data is incorrect.");
        Assert.AreEqual(1.23f, flushedData[0][0], "First float is incorrect.");
        Assert.AreEqual(4.56f, flushedData[0][1], "Second float is incorrect.");
        Assert.AreEqual(7.89f, flushedData[0][2], "Third float is incorrect.");
    }

    [TearDown]
    public void Teardown()
    {
        _udpStreamer.StopCollecting();
    }
}