using MarsRoverSolution.Models;

namespace MarsRoverSolution.Services;

public interface IInputValidatorService
{
    void ValidatePlateau(Plateau plateau);
    void ValidateRoverInput(RoverInput roverInput, Plateau plateau);
}

public class InputValidatorService : IInputValidatorService
{
    private static readonly HashSet<char> ValidDirections = new() { 'N', 'E', 'S', 'W' };
    private static readonly HashSet<char> ValidCommands = new() { 'L', 'R', 'M' };

    public void ValidatePlateau(Plateau plateau)
    {
        if (plateau.X < 0)
        {
            throw new ArgumentException($"Plateau X coordinate must be non-negative, but got {plateau.X}.", nameof(plateau));
        }

        if (plateau.Y < 0)
        {
            throw new ArgumentException($"Plateau Y coordinate must be non-negative, but got {plateau.Y}.", nameof(plateau));
        }
    }

    public void ValidateRoverInput(RoverInput roverInput, Plateau plateau)
    {
        if (roverInput == null)
        {
            throw new ArgumentNullException(nameof(roverInput), "Rover input cannot be null.");
        }

        // Validate position format
        var positionParts = roverInput.Position?.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (positionParts == null || positionParts.Length != 3)
        {
            throw new ArgumentException($"Invalid rover position format: '{roverInput.Position}'. Expected format: 'X Y D' (e.g., '1 2 N')", nameof(roverInput));
        }

        // Validate X coordinate
        if (!int.TryParse(positionParts[0], out int x) || x < 0)
        {
            throw new ArgumentException($"Invalid rover X coordinate: '{positionParts[0]}'. Must be a non-negative integer.", nameof(roverInput));
        }

        // Validate Y coordinate
        if (!int.TryParse(positionParts[1], out int y) || y < 0)
        {
            throw new ArgumentException($"Invalid rover Y coordinate: '{positionParts[1]}'. Must be a non-negative integer.", nameof(roverInput));
        }

        // Validate direction
        if (positionParts[2].Length != 1 || !ValidDirections.Contains(positionParts[2][0]))
        {
            throw new ArgumentException($"Invalid rover direction: '{positionParts[2]}'. Must be one of: N, E, S, W", nameof(roverInput));
        }

        // Validate position is within plateau bounds
        if (x > plateau.X)
        {
            throw new ArgumentException($"Rover X coordinate {x} exceeds plateau width {plateau.X}.", nameof(roverInput));
        }

        if (y > plateau.Y)
        {
            throw new ArgumentException($"Rover Y coordinate {y} exceeds plateau height {plateau.Y}.", nameof(roverInput));
        }

        // Validate commands
        if (roverInput.Commands == null)
        {
            throw new ArgumentException("Rover commands cannot be null.", nameof(roverInput));
        }

        var invalidCommands = roverInput.Commands.Where(c => !ValidCommands.Contains(c)).ToList();
        if (invalidCommands.Any())
        {
            var invalidChars = string.Join(", ", invalidCommands.Distinct());
            throw new ArgumentException($"Invalid command characters found: {invalidChars}. Valid commands are: L (Left), R (Right), M (Move)", nameof(roverInput));
        }
    }
}

