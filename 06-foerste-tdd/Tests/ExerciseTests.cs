using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Constructor_PreservesDataAndStartsIncomplete()
    {
        var task = new MissionTask(7, "Sjekk antenne");
        Assert.Equal(7, task.Id);
        Assert.Equal("Sjekk antenne", task.Title);
        Assert.False(task.IsCompleted);
    }
    [Fact]
    public void Complete_SetsIsCompletedToTrue()
    {
        //arrange
        var task = new MissionTask(7, "sjekk antenne");

        //act
        task.Complete();

        //assert
        Assert.True(task.IsCompleted);
    }
    [Fact]
    public void Complete_CalledTwice()
    {
        //arrange
        var task = new MissionTask(7, "sjekk antenne");

        //act
        task.Complete();
        task.Complete();

        //assert
        Assert.True(task.IsCompleted);
        Assert.Equal(7, task.Id);
        Assert.Equal("sjekk antenne", task.Title);
    }
}
