using WarhammerMinimal.Models;
using Xunit;

namespace WarhammerMinimal.Tests;

public class UnitValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Id_ThrowsOnWhitespace(string v)
        => Assert.Throws<ArgumentException>(() => new Unit { Id = v });

    [Fact]
    public void Name_ThrowsOnEmpty()
        => Assert.Throws<ArgumentException>(() => new Unit { Name = "" });

    [Fact]
    public void X_ThrowsOnNegative()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { X = -1 });

    [Fact]
    public void Y_ThrowsOnNegative()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { Y = -1 });

    [Fact]
    public void MaxHp_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { MaxHp = 0 });

    [Fact]
    public void MaxHp_ClampsCurrentHp_WhenLowered()
    {
        var u = new Unit { MaxHp = 20, Hp = 15 };
        u.MaxHp = 10;
        Assert.Equal(10, u.Hp);
    }

    [Fact]
    public void Hp_ThrowsWhenAboveMaxHp()
    {
        var u = new Unit { MaxHp = 10, Hp = 5 };
        Assert.Throws<ArgumentOutOfRangeException>(() => u.Hp = 11);
    }

    [Fact]
    public void Hp_AllowsValueEqualToMaxHp()
    {
        var u = new Unit { MaxHp = 10, Hp = 5 };
        u.Hp = 10;
        Assert.Equal(10, u.Hp);
    }

    [Fact]
    public void Damage_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { Damage = 0 });

    [Fact]
    public void Damage_AllowsOne()
    {
        var u = new Unit { Damage = 1 };
        Assert.Equal(1, u.Damage);
    }

    [Fact]
    public void MoveRange_ThrowsOnNegative()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { MoveRange = -1 });

    [Fact]
    public void MoveRange_AllowsZero()
    {
        var u = new Unit { MoveRange = 0 };
        Assert.Equal(0, u.MoveRange);
    }

    [Fact]
    public void AttackRange_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { AttackRange = 0 });

    [Fact]
    public void AttackRange_AllowsOne()
    {
        var u = new Unit { AttackRange = 1 };
        Assert.Equal(1, u.AttackRange);
    }

    [Fact]
    public void MaxAp_ThrowsOnZero()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { MaxAp = 0 });

    [Fact]
    public void MaxAp_ClampsCurrentAp_WhenLowered()
    {
        var u = new Unit { MaxAp = 2, Ap = 2 };
        u.MaxAp = 1;
        Assert.Equal(1, u.Ap);
    }

    [Fact]
    public void Ap_ThrowsOnNegative()
    {
        var u = new Unit { MaxAp = 2 };
        Assert.Throws<ArgumentOutOfRangeException>(() => u.Ap = -1);
    }

    [Fact]
    public void Ap_ThrowsWhenAboveMaxAp()
    {
        var u = new Unit { MaxAp = 2 };
        Assert.Throws<ArgumentOutOfRangeException>(() => u.Ap = 3);
    }

    [Fact]
    public void Ap_AllowsZero()
    {
        var u = new Unit { MaxAp = 2 };
        u.Ap = 0;
        Assert.Equal(0, u.Ap);
    }

    [Fact]
    public void RageTurnsLeft_ThrowsOnNegative()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { RageTurnsLeft = -1 });

    [Fact]
    public void RageTurnsLeft_AllowsZero()
    {
        var u = new Unit { RageTurnsLeft = 0 };
        Assert.Equal(0, u.RageTurnsLeft);
    }

    [Fact]
    public void CurseTurnsLeft_ThrowsOnNegative()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Unit { CurseTurnsLeft = -1 });

    [Fact]
    public void CurseTurnsLeft_AllowsZero()
    {
        var u = new Unit { CurseTurnsLeft = 0 };
        Assert.Equal(0, u.CurseTurnsLeft);
    }

    [Fact]
    public void ActiveAbilities_AllowsEmptyList()
    {
        var u = new Unit { ActiveAbilities = new() };
        Assert.Empty(u.ActiveAbilities);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void IsAlive_ComputedFromHp(int hp, bool expected)
    {
        var u = new Unit { MaxHp = 10, Hp = hp };
        Assert.Equal(expected, u.IsAlive);
    }
}