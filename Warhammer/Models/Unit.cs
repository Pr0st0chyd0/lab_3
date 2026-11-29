using System.Security.Cryptography;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace WarhammerMinimal.Models;

public class Unit
{
    public string Id
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Id не может быть пустым.", nameof(value));
            field = value;
        }
    } = Guid.NewGuid().ToString();
    public string Name
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Имя юнита не может быть пустым.", nameof(value));
            field = value;
        }
    } = "Unit";
    public Team Team { get; set; }
    public int X
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Координата X не может быть отрицательной.");
            field = value;
        }
    }
    public int Y
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Координата Y не может быть отрицательной.");
            field = value;
        }
    }
    public int MaxHp
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "MaxHp должен быть не меньше 1.");
            if (Hp > value)
                Hp = value;
            field = value;
        }
    }
    public int Hp
    {
        get;
        set
        {
            if (value > MaxHp)
                throw new ArgumentOutOfRangeException(nameof(value), $"HP не может превышать MaxHp ({MaxHp}).");
            field = value;
        }
    }
    public int Damage
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Урон должен быть не меньше 1.");
            field = value;
        }
    }
    public int MoveRange
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Дальность движения не может быть отрицательной.");
            field = value;
        }
    } = 2;
    public int AttackRange
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Дальность атаки должна быть не меньше 1.");
            field = value;
        }
    } = 1;

    public int MaxAp
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "MaxAp должен быть не меньше 1.");
            if (Ap > value)
                Ap = value;
            field = value;
        }
    } = 2;
    public int Ap
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "AP не может быть отрицательным.");
            if (value > MaxAp)
                throw new ArgumentOutOfRangeException(nameof(value), $"AP не может превышать MaxAp ({MaxAp}).");
            field = value;
        }
    } = 2;

    public List<string> ActiveAbilities { get; set; } = new();
    public List<string> PassiveAbilities { get; set; } = new();

    public int RageTurnsLeft
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Остаток ходов ярости не может быть отрицательным.");
            field = value;
        }
    } = 0;
    public int CurseTurnsLeft
    {
        get;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Остаток ходов проклятия не может быть отрицательным.");
            field = value;
        }
    } = 0;

    [JsonIgnore] public bool IsAlive => Hp > 0;
}