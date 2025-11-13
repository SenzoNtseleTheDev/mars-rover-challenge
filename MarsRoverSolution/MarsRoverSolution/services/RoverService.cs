using MarsRoverSolution.Models;

namespace MarsRoverSolution.Services;

public interface IRoverService
{
    List<string> ExecuteCommands(Plateau plateau, List<RoverInput> roverInputs);
}

public class RoverService : IRoverService
{
    private readonly IInputValidatorService _validator;

    public RoverService(IInputValidatorService validator)
    {
        _validator = validator;
    }

    private enum Direction { N, E, S, W }

    public List<string> ExecuteCommands(Plateau plateau, List<RoverInput> roverInputs)
    {
        if (plateau == null)
        {
            throw new ArgumentNullException(nameof(plateau), "Plateau cannot be null.");
        }

        if (roverInputs == null || roverInputs.Count == 0)
        {
            throw new ArgumentException("At least one rover is required.", nameof(roverInputs));
        }

        _validator.ValidatePlateau(plateau);

        var results = new List<string>();

        foreach (var roverInput in roverInputs)
        {
            _validator.ValidateRoverInput(roverInput, plateau);

            var parts = roverInput.Position.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            var dir = Enum.Parse<Direction>(parts[2]);

            foreach (char cmd in roverInput.Commands)
            {
                switch (cmd)
                {
                    case 'L':
                        dir = TurnLeft(dir);
                        break;
                    case 'R':
                        dir = TurnRight(dir);
                        break;
                    case 'M':
                        (x, y) = Move(x, y, dir, plateau);
                        break;
                }
            }

            results.Add($"{x} {y} {dir}");
        }

        return results;
    }

    private static Direction TurnLeft(Direction current)
    {
        return current switch
        {
            Direction.N => Direction.W,
            Direction.W => Direction.S,
            Direction.S => Direction.E,
            Direction.E => Direction.N,
            _ => current
        };
    }

    private static Direction TurnRight(Direction current)
    {
        return current switch
        {
            Direction.N => Direction.E,
            Direction.E => Direction.S,
            Direction.S => Direction.W,
            Direction.W => Direction.N,
            _ => current
        };
    }

    private static (int x, int y) Move(int x, int y, Direction dir, Plateau plateau)
    {
        return dir switch
        {
            Direction.N when y < plateau.Y => (x, y + 1),
            Direction.E when x < plateau.X => (x + 1, y),
            Direction.S when y > 0 => (x, y - 1),
            Direction.W when x > 0 => (x - 1, y),
            _ => (x, y)
        };
    }
}
