using NUnit.Framework;
using System.Collections.Generic;
using Local.BNMManager.Device.Streamers.utils;

public class FreezableListTests
{
    private FreezableList<int> _freezableList;

    [SetUp]
    public void SetUp()
    {
        _freezableList = new FreezableList<int>();
    }

    [TearDown]
    public void TearDown()
    {
        _freezableList = null;
    }

    [Test]
    public void Add_ShouldAddToList_WhenNotFrozen()
    {
        _freezableList.Add(1);
        Assert.AreEqual(1, _freezableList.Count);
        Assert.AreEqual(1, _freezableList[0]);
    }

    [Test]
    public void Add_ShouldAddToQueue_WhenFrozen()
    {
        _freezableList.Freeze();
        _freezableList.Add(1);
        _freezableList.Add(2);
        Assert.AreEqual(0, _freezableList.Count);
        var queue = _freezableList.GetQueue();
        Assert.AreEqual(2, queue.Count);
        Assert.AreEqual(1, queue[0]);
        Assert.AreEqual(2, queue[1]);
    }

    [Test]
    public void Freeze_ShouldPreventAddingToList()
    {
        _freezableList.Add(1);
        _freezableList.Freeze();
        _freezableList.Add(2);
        Assert.AreEqual(1, _freezableList.Count);
        Assert.AreEqual(1, _freezableList[0]);
        Assert.AreEqual(1, _freezableList.GetQueue().Count);
        Assert.AreEqual(2, _freezableList.GetQueue()[0]);
    }

    [Test]
    public void Unfreeze_ShouldAddQueueItemsToList()
    {
        _freezableList.Freeze();
        _freezableList.Add(1);
        _freezableList.Add(2);
        _freezableList.Unfreeze();
        Assert.AreEqual(2, _freezableList.Count);
        Assert.AreEqual(1, _freezableList[0]);
        Assert.AreEqual(2, _freezableList[1]);
    }

    [Test]
    public void Unfreeze_ShouldClearQueueAfterAddingItems()
    {
        _freezableList.Freeze();
        _freezableList.Add(1);
        _freezableList.Add(2);
        _freezableList.Unfreeze();
        Assert.AreEqual(0, _freezableList.GetQueue().Count);
    }

    [Test]
    public void Unfreeze_ShouldAllowAddingNewItems()
    {
        _freezableList.Freeze();
        _freezableList.Add(1);
        _freezableList.Unfreeze();
        _freezableList.Add(2);
        Assert.AreEqual(2, _freezableList.Count);
        Assert.AreEqual(2, _freezableList[1]);
    }

    [Test]
    public void Unfreeze_ShouldNotAddItemsIfQueueIsEmpty()
    {
        _freezableList.Freeze();
        _freezableList.Unfreeze();
        Assert.AreEqual(0, _freezableList.Count);
        Assert.AreEqual(0, _freezableList.GetQueue().Count);
    }

    [Test]
    public void MultipleFreezeUnfreeze_Cycles_ShouldBehaveCorrectly()
    {
        _freezableList.Add(1);
        _freezableList.Freeze();
        _freezableList.Add(2);
        _freezableList.Unfreeze();
        _freezableList.Freeze();
        _freezableList.Add(3);
        _freezableList.Unfreeze();
        Assert.AreEqual(3, _freezableList.Count);
        Assert.AreEqual(1, _freezableList[0]);
        Assert.AreEqual(2, _freezableList[1]);
        Assert.AreEqual(3, _freezableList[2]);
        Assert.AreEqual(0, _freezableList.GetQueue().Count);
    }
}
