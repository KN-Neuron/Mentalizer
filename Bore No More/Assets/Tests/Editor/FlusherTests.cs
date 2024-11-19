using NUnit.Framework;
using System.Collections.Generic;
using NSubstitute;
using Local.BNMManager.Device.Streamers.utils;

public class FlusherTests
{
    [Test]
    public void Flush_ShouldReturnNull_WhenNoDataInList()
    {

        var emptyList = new FreezableList<float[]>();

        var result = Flusher<float[]>.Flush(emptyList);

        Assert.IsNull(result, "Flush should return null when the list is empty.");
    }

    [Test]
    public void Flush_ShouldReturnData_WhenDataExistsInList()
    {
        var listWithData = new FreezableList<float[]>();
        listWithData.Add(new float[] { 1.0f, 2.0f, 3.0f });
        listWithData.Add(new float[] { 4.0f, 5.0f, 6.0f });

        var result = Flusher<float[]>.Flush(listWithData);

        Assert.AreEqual(2, result.Count, "Flush should return the correct number of elements.");
        Assert.AreEqual(new float[] { 1.0f, 2.0f, 3.0f }, result[0]);
        Assert.AreEqual(new float[] { 4.0f, 5.0f, 6.0f }, result[1]);
        Assert.AreEqual(0, listWithData.Count, "The list should be cleared after flushing.");
    }

    [Test]
    public void Flush_ShouldFreezeAndUnfreezeList()
    {
        var mockList = Substitute.For<FreezableList<float[]>>();

        mockList.When(x => x.Freeze()).DoNotCallBase(); 
        mockList.When(x => x.Unfreeze()).DoNotCallBase(); 
        mockList.When(x => x.Clear()).DoNotCallBase(); 
        mockList.When(x => x.Add(Arg.Any<float[]>())).DoNotCallBase(); 

        var result = Flusher<float[]>.Flush(mockList);

        mockList.Received().Freeze();  
        mockList.Received().Unfreeze();  
        mockList.Received().Clear(); 
    }
}
