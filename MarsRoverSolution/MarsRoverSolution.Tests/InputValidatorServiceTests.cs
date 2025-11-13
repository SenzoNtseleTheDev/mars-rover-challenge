using MarsRoverSolution.Models;
using MarsRoverSolution.Services;
using FluentAssertions;

namespace MarsRoverSolution.Tests.Services;

public class InputValidatorServiceTests
{
    private readonly InputValidatorService _validator;

    public InputValidatorServiceTests()
    {
        _validator = new InputValidatorService();
    }

    [Fact]
    public void ValidatePlateau_ShouldAcceptValidPlateau()
    {
        // Arrange
        var plateau = new Plateau(5, 5);

        // Act & Assert
        var act = () => _validator.ValidatePlateau(plateau);
        act.Should().NotThrow();
    }

    [Fact]
    public void ValidatePlateau_ShouldThrowOnNegativeX()
    {
        // Arrange
        var plateau = new Plateau(-1, 5);

        // Act & Assert
        var act = () => _validator.ValidatePlateau(plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Plateau X coordinate must be non-negative*");
    }

    [Fact]
    public void ValidatePlateau_ShouldThrowOnNegativeY()
    {
        // Arrange
        var plateau = new Plateau(5, -1);

        // Act & Assert
        var act = () => _validator.ValidatePlateau(plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Plateau Y coordinate must be non-negative*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldAcceptValidInput()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 2 N", "LMR");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().NotThrow();
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnNullRoverInput()
    {
        // Arrange
        var plateau = new Plateau(5, 5);

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(null!, plateau);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnInvalidPositionFormat()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 2", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid rover position format*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnInvalidXCoordinate()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("abc 2 N", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid rover X coordinate*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnInvalidYCoordinate()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 xyz N", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid rover Y coordinate*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnNegativeX()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("-1 2 N", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid rover X coordinate*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnInvalidDirection()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 2 X", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid rover direction*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnXExceedingPlateau()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("6 2 N", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Rover X coordinate 6 exceeds plateau width 5*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnYExceedingPlateau()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("2 6 N", "M");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Rover Y coordinate 6 exceeds plateau height 5*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnNullCommands()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 2 N", null!);

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Rover commands cannot be null*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldThrowOnInvalidCommandCharacters()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 2 N", "LMXRM");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid command characters found*");
    }

    [Fact]
    public void ValidateRoverInput_ShouldAcceptEmptyCommands()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var roverInput = new RoverInput("1 2 N", "");

        // Act & Assert
        var act = () => _validator.ValidateRoverInput(roverInput, plateau);
        act.Should().NotThrow();
    }

    [Fact]
    public void ValidateRoverInput_ShouldAcceptAllValidDirections()
    {
        // Arrange
        var plateau = new Plateau(5, 5);
        var directions = new[] { "N", "E", "S", "W" };

        // Act & Assert
        foreach (var dir in directions)
        {
            var roverInput = new RoverInput($"1 2 {dir}", "M");
            var act = () => _validator.ValidateRoverInput(roverInput, plateau);
            act.Should().NotThrow();
        }
    }
}

