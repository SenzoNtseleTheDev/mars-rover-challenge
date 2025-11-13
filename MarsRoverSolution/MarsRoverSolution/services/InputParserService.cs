using MarsRoverSolution.Models;

namespace MarsRoverSolution.Services;

public interface IInputParserService
{
    (Plateau plateau, List<RoverInput> rovers) ParseMultilineInput(string input);
}

public class InputParserService : IInputParserService
{
    public (Plateau plateau, List<RoverInput> rovers) ParseMultilineInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input cannot be empty.", nameof(input));
        }

        var lines = input.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();

        if (lines.Length < 3)
        {
            throw new ArgumentException("Input must contain at least the plateau size and one rover (position and commands).", nameof(input));
        }

        if (lines.Length % 2 == 0)
        {
            throw new ArgumentException("Input format is invalid. Expected: plateau size, then pairs of lines (position and commands) for each rover.", nameof(input));
        }

        // Parse plateau (first line)
        var plateau = ParsePlateau(lines[0]);

        // Parse rovers (remaining lines in pairs)
        var rovers = new List<RoverInput>();
        for (int i = 1; i < lines.Length; i += 2)
        {
            if (i + 1 >= lines.Length)
            {
                throw new ArgumentException($"Rover at line {i + 1} is missing its command string.", nameof(input));
            }

            var position = lines[i];
            var commands = lines[i + 1];
            rovers.Add(new RoverInput(position, commands));
        }

        return (plateau, rovers);
    }

    private static Plateau ParsePlateau(string line)
    {
        var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
        {
            throw new ArgumentException($"Invalid plateau format: '{line}'. Expected format: 'X Y' (e.g., '5 5')", nameof(line));
        }

        if (!int.TryParse(parts[0], out int x) || x < 0)
        {
            throw new ArgumentException($"Invalid plateau X coordinate: '{parts[0]}'. Must be a non-negative integer.", nameof(line));
        }

        if (!int.TryParse(parts[1], out int y) || y < 0)
        {
            throw new ArgumentException($"Invalid plateau Y coordinate: '{parts[1]}'. Must be a non-negative integer.", nameof(line));
        }

        return new Plateau(x, y);
    }
}

