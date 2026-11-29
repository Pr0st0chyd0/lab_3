namespace WarhammerMinimal.Models;

public class GameState
{
    public int Width
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Ширина поля должна быть не меньше 1.");
            if (value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Ширина поля слишком велика (макс. 100).");
            field = value;
        }
    } = 10;
    public int Height
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Высота поля должна быть не меньше 1.");
            if (value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Высота поля слишком велика (макс. 100).");
            field = value;
        }
    } = 8;
    public List<List<TileKind>> Tiles { get; set; } = new();
    public List<Unit> Units { get; set; } = new();
    public Team CurrentTeam { get; set; } = Team.Imperium;
    public int TurnNumber
    {
        get;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Номер хода должен быть не меньше 1.");
            field = value;
        }
    } = 1;
}