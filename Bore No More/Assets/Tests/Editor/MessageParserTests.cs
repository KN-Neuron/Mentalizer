using NUnit.Framework;
using Local.BNMManager.Device.Streamers.utils;
using System;
using System.Globalization;
using System.Linq;
using UnityEngine.TestTools;
using UnityEngine;

public class MessageParserTests
{
    [Test]
    public void ParseRow_ShouldReturnCorrectFloats_WithCorrectInput()
    {

        string input = "1.23,4.56,7.89";
        char separator = ',';


        float[] result = MessageParser.ParseRow(input, separator);


        Assert.AreEqual(3, result.Length, "The number of elements is incorrect.");
        Assert.AreEqual(1.23f, result[0], "First float is incorrect.");
        Assert.AreEqual(4.56f, result[1], "Second float is incorrect.");
        Assert.AreEqual(7.89f, result[2], "Third float is incorrect.");
    }

    [Test]
    public void ParseRow_ShouldReturnEmptyArray_WithCharacterInput()
    {
        string input = "1.23,abc,7.89"; 
        char separator = ',';

        LogAssert.Expect(LogType.Error, "Error during parsing: Input string was not in a correct format. 1.23,abc,7.89");

        float[] result = MessageParser.ParseRow(input, separator);


        Assert.AreEqual(0, result.Length, "The result should be an empty array due to invalid input.");
    }

    [Test]
    public void ParseRow_ShouldReturnEmptyArray_WhitEmptyInput()
    {

        string input = "";
        char separator = ',';

        LogAssert.Expect(LogType.Error, "Error during parsing: Input string was not in a correct format. ");
        float[] result = MessageParser.ParseRow(input, separator);


        Assert.AreEqual(0, result.Length, "The number of elements should be 0.");
    }

    [Test]
    public void ParseRow_ShouldReturnSingleElement_WithSingleValueInput()
    {

        string input = "42.42";
        char separator = ',';


        float[] result = MessageParser.ParseRow(input, separator);


        Assert.AreEqual(1, result.Length, "The number of elements should be 1 for a single number.");
        Assert.AreEqual(42.42f, result[0], "The single element should be 42.42.");
    }

    [Test]
    public void ParseRow_ShouldReturnEmptyArray_WithMultipleSeparators()
    {
        string input = "1.23,,,4.56,,,7.89";
        char separator = ',';

        LogAssert.Expect(LogType.Error, "Error during parsing: Input string was not in a correct format. 1.23,,,4.56,,,7.89");

        float[] result = MessageParser.ParseRow(input, separator);

        Assert.AreEqual(0, result.Length, "The number of elements should be 0.");
    }
}