using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Pop_EmptyStack_ThrowsInvalidOperationException()
    {
        //arrange
        var stack = new CargoStack<string>();
        //act & assert
        Assert.Throws<InvalidOperationException>(() => stack.Pop());
        Assert.Equal(0, stack.Count);
    }


    [Fact]
    public void PushAndPop_StringStack_ReturnLifoOrder()
    {
        //arrange
        var stack = new CargoStack<string>();

        //act
        stack.Push("A");
        stack.Push("B");

        //assert
        Assert.Equal(2, stack.Count);

        Assert.Equal("B", stack.Pop());
        Assert.Equal(1, stack.Count);

        Assert.Equal("A", stack.Pop());
        Assert.Equal(0, stack.Count);
    }

    [Fact]
    public void PushAndPop_IntStack_ReturnsCorrectValue()
    {
        //arrange
        var stack = new CargoStack<int>();

        //act
        stack.Push(7);

        int result = stack.Pop();

        //assert
        Assert.Equal(7, result);
        Assert.Equal(0, stack.Count);
        
    }

    [Fact]
    public void Stack_CanBeReusedAfterBeingEmptied()
    {
        //arrange
        var stack = new CargoStack<string>();

        //act
        stack.Push("A");

        //assert
        Assert.Equal("A", stack.Pop());
        Assert.Equal(0, stack.Count);

        //act - reuse the stack
        stack.Push("C");

        //assert
        Assert.Equal("C", stack.Pop());
        Assert.Equal(0, stack.Count);
    }
}
