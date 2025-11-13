using MarsRoverSolution.Models;
using MarsRoverSolution.Services;
using FluentAssertions;

namespace MarsRoverSolution.Tests.Services;

public class InputParserServiceTests
{
    private readonly InputParserService _parser;

    public InputParserServiceTests()
    {
        _parser = new InputParserService();
    }

    [Fact]
    public void ParseMultilineInput_ShouldParseValidInput()
    {
        // Arrange
        var input = "5 5\n1 2 N\nLMLMLMLMM\n3 3 E\nMMRMMRMRRM";

        // Act
        var (plateau, rovers) = _parser.ParseMultilineInput(input);

        // Assert
        plateau.Should().Be(new Plateau(5, 5));
        rovers.Should().HaveCount(2);
        rovers[0].Position.Should().Be("1 2 N");
        rovers[0].Commands.Should().Be("LMLMLMLMM");
        rovers[1].Position.Should().Be("3 3 E");
        rovers[1].Commands.Should().Be("MMRMMRMRRM");
    }

    [Fact]
    public void ParseMultilineInput_ShouldHandleWindowsLineEndings()
    {
        // Arrange
        var input = "5 5\r\n1 2 N\r\nLMLMLMLMM";

        // Act
        var (plateau, rovers) = _parser.ParseMultilineInput(input);

        // Assert
        plateau.Should().Be(new Plateau(5, 5));
        rovers.Should().HaveCount(1);
        rovers[0].Position.Should().Be("1 2 N");
        rovers[0].Commands.Should().Be("LMLMLMLMM");
    }

    [Fact]
    public void ParseMultilineInput_ShouldHandleMultipleRovers()
    {
        // Arrange
        var input = "10 10\n0 0 N\nM\n5 5 S\nMM\n9 9 E\nL";

        // Act
        var (plateau, rovers) = _parser.ParseMultilineInput(input);

        // Assert
        plateau.Should().Be(new Plateau(10, 10));
        rovers.Should().HaveCount(3);
        rovers[0].Position.Should().Be("0 0 N");
        rovers[0].Commands.Should().Be("M");
        rovers[1].Position.Should().Be("5 5 S");
        rovers[1].Commands.Should().Be("MM");
        rovers[2].Position.Should().Be("9 9 E");
        rovers[2].Commands.Should().Be("L");
    }

    [Fact]
    public void ParseMultilineInput_ShouldIgnoreEmptyLines()
    {
        // Arrange
        var input = "5 5\n\n1 2 N\n\nLMLMLMLMM\n\n";

        // Act
        var (plateau, rovers) = _parser.ParseMultilineInput(input);

        // Assert
        plateau.Should().Be(new Plateau(5, 5));
        rovers.Should().HaveCount(1);
    }

    [Fact]
    public void ParseMultilineInput_ShouldTrimWhitespace()
    {
        // Arrange
        var input = "  5  5  \n  1  2  N  \n  LMLMLMLMM  ";

        // Act
        var (plateau, rovers) = _parser.ParseMultilineInput(input);

        // Assert
        plateau.Should().Be(new Plateau(5, 5));
        rovers[0].Position.Should().Be("1  2  N");
        rovers[0].Commands.Should().Be("LMLMLMLMM");
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnEmptyInput()
    {
        // Act & Assert
        var act = () => _parser.ParseMultilineInput("");
        act.Should().Throw<ArgumentException>()
            .WithMessage("Input cannot be empty.*");
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnNullInput()
    {
        // Act & Assert
        var act = () => _parser.ParseMultilineInput(null!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnInsufficientLines()
    {
        // Arrange
        var input = "5 5\n1 2 N";

        // Act & Assert
        var act = () => _parser.ParseMultilineInput(input);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Input must contain at least the plateau size and one rover*");
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnEvenNumberOfLines()
    {
        // Arrange
        var input = "5 5\n1 2 N\nLMLMLMLMM\n3 3 E";

        // Act & Assert
        var act = () => _parser.ParseMultilineInput(input);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*pairs of lines*");
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnInvalidPlateauFormat()
    {
        // Arrange
        var input = "5\n1 2 N\nLMLMLMLMM";

        // Act & Assert
        var act = () => _parser.ParseMultilineInput(input);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid plateau format*");
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnInvalidPlateauCoordinates()
    {
        // Arrange
        var input = "5 abc\n1 2 N\nLMLMLMLMM";

        // Act & Assert
        var act = () => _parser.ParseMultilineInput(input);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid plateau Y coordinate*");
    }

    [Fact]
    public void ParseMultilineInput_ShouldThrowOnNegativePlateauCoordinates()
    {
        // Arrange
        var input = "-5 5\n1 2 N\nLMLMLMLMM";

        // Act & Assert
        var act = () => _parser.ParseMultilineInput(input);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*non-negative integer*");
    }
}

