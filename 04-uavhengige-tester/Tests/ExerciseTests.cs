using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Constructor_StartsEmpty()
    {
        var bay = new CargoBay();
        Assert.Equal(0, bay.Count);
    }

    [Fact]
    public void Constructor_AddsFood()
    {
        //assign
        var bay = new CargoBay();
        //act
        bay.TryAdd("mat");
        //assert
        Assert.Equal(1, bay.Count);
    }

    [Fact]
    public void Constructor_DoubleTryAdd()
    {
        //assign
        var bay = new CargoBay();
        //act
        bay.TryAdd("vann");
        bay.TryAdd("fisk");
        //assert
        Assert.Equal(2, bay.Count);
    }

    [Fact]
    public void Constructor_FailTryAddThrice()
    {
        //assign
        var bay = new CargoBay();
        //act
        bay.TryAdd("mat");
        bay.TryAdd("vann");
        bool result = bay.TryAdd("verktøy");
        //assert
        Assert.False(result); //succeeds so long as 'result' is False
        Assert.Equal(2, bay.Count);
    }

    [Fact]
    public void Constructor_DoubleBayCheck()
    {
        //assign
        var bayOne = new CargoBay();
        var bayTwo = new CargoBay();
        //act
        bayOne.TryAdd("cargo");
        //assert
        Assert.Equal(1, bayOne.Count);
        Assert.Equal(0, bayTwo.Count);
    }
}
