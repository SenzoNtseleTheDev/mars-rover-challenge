namespace MarsRoverSolution.Models;

public record Plateau(int X, int Y);
public record RoverInput(string Position, string Commands);
public record RoverRequest(Plateau Plateau, List<RoverInput> Rovers);
public record RoverResult(List<string> Results);
public record SimulateRequest(string? Input = null, Plateau? Plateau = null, List<RoverInput>? Rovers = null);
public record ErrorResponse(string Error, string? Details = null);
