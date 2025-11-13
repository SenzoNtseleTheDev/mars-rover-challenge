using MarsRoverSolution.Models;
using MarsRoverSolution.Services;
using FluentAssertions;

namespace MarsRoverSolution.Tests.Services
{
    public class RoverServiceTests
    {
        private readonly RoverService _roverService;

        public RoverServiceTests()
        {
            var validator = new InputValidatorService();
            _roverService = new RoverService(validator);
        }

        [Fact]
        public void ExecuteCommands_ShouldReturnCorrectFinalPositions()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("1 2 N", "LMLMLMLMM"),
                new RoverInput("3 3 E", "MMRMMRMRRM")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "1 3 N", "5 1 E" });
        }

        [Fact]
        public void Rover_ShouldNotMoveOutsidePlateauBoundaries()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("0 0 S", "MMMMMM"),
                new RoverInput("5 5 N", "MMMMMM")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "0 0 S", "5 5 N" });
        }

        [Fact]
        public void EmptyCommands_ShouldKeepRoverInSamePosition()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 E", "")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 2 E" });
        }

        [Fact]
        public void TurnLeft_ShouldRotateCorrectly()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 N", "L"),  // N -> W
                new RoverInput("2 2 W", "L"),    // W -> S
                new RoverInput("2 2 S", "L"),   // S -> E
                new RoverInput("2 2 E", "L")    // E -> N
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 2 W", "2 2 S", "2 2 E", "2 2 N" });
        }

        [Fact]
        public void TurnRight_ShouldRotateCorrectly()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 N", "R"),  // N -> E
                new RoverInput("2 2 E", "R"),  // E -> S
                new RoverInput("2 2 S", "R"),  // S -> W
                new RoverInput("2 2 W", "R")   // W -> N
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 2 E", "2 2 S", "2 2 W", "2 2 N" });
        }

        [Fact]
        public void MultipleTurns_ShouldWorkCorrectly()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 N", "RRRR"),  // 4 right turns = full circle
                new RoverInput("2 2 N", "LLLL")   // 4 left turns = full circle
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 2 N", "2 2 N" });
        }

        [Fact]
        public void MoveNorth_ShouldIncreaseY()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 N", "M")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 3 N" });
        }

        [Fact]
        public void MoveSouth_ShouldDecreaseY()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 S", "M")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 1 S" });
        }

        [Fact]
        public void MoveEast_ShouldIncreaseX()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 E", "M")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "3 2 E" });
        }

        [Fact]
        public void MoveWest_ShouldDecreaseX()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("2 2 W", "M")
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "1 2 W" });
        }

        [Fact]
        public void BoundaryAtOrigin_ShouldPreventMovement()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("0 0 S", "M"),  // Can't move south
                new RoverInput("0 0 W", "M")   // Can't move west
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "0 0 S", "0 0 W" });
        }

        [Fact]
        public void BoundaryAtMax_ShouldPreventMovement()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("5 5 N", "M"),  // Can't move north
                new RoverInput("5 5 E", "M")   // Can't move east
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "5 5 N", "5 5 E" });
        }

        [Fact]
        public void ComplexSequence_ShouldWorkCorrectly()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>
            {
                new RoverInput("0 0 N", "MMRMMRMMRMM")  // Move, turn, move, etc.
            };

            // Act
            var results = _roverService.ExecuteCommands(plateau, rovers);

            // Assert
            results.Should().BeEquivalentTo(new List<string> { "2 2 S" });
        }

        [Fact]
        public void ExecuteCommands_ShouldThrowOnNullPlateau()
        {
            // Arrange
            var rovers = new List<RoverInput> { new RoverInput("1 2 N", "M") };

            // Act & Assert
            var act = () => _roverService.ExecuteCommands(null!, rovers);
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void ExecuteCommands_ShouldThrowOnNullRovers()
        {
            // Arrange
            var plateau = new Plateau(5, 5);

            // Act & Assert
            var act = () => _roverService.ExecuteCommands(plateau, null!);
            act.Should().Throw<ArgumentException>()
                .WithMessage("*At least one rover is required*");
        }

        [Fact]
        public void ExecuteCommands_ShouldThrowOnEmptyRovers()
        {
            // Arrange
            var plateau = new Plateau(5, 5);
            var rovers = new List<RoverInput>();

            // Act & Assert
            var act = () => _roverService.ExecuteCommands(plateau, rovers);
            act.Should().Throw<ArgumentException>()
                .WithMessage("*At least one rover is required*");
        }
    }
}
