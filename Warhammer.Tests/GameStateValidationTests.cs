using WarhammerMinimal.Models;
using Xunit;

namespace WarhammerMinimal.Tests;

public class GameStateValidationTests
{
    [Fact]
    public void Width_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GameState { Width = 0 });

    [Fact]
    public void Width_ThrowsWhenTooLarge()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GameState { Width = 101 });

    [Fact]
    public void Width_AllowsOne()
    {
        var s = new GameState { Width = 1 };
        Assert.Equal(1, s.Width);
    }

    [Fact]
    public void Height_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GameState { Height = 0 });

    [Fact]
    public void Height_ThrowsWhenTooLarge()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GameState { Height = 101 });

    [Fact]
    public void Height_AllowsOne()
    {
        var s = new GameState { Height = 1 };
        Assert.Equal(1, s.Height);
    }

    [Fact]
    public void TurnNumber_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GameState { TurnNumber = 0 });

    [Fact]
    public void TurnNumber_AllowsOne()
    {
        var s = new GameState { TurnNumber = 1 };
        Assert.Equal(1, s.TurnNumber);
    }
}