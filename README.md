# Mars Rover Simulator

A full-stack implementation of the classic Mars Rover problem with an ASP.NET Core backend and Angular frontend.

## Overview

This application simulates the movement of rovers on a rectangular plateau on Mars. Rovers can be given commands to move forward (M), turn left (L), or turn right (R). The system supports multiple rovers and ensures they stay within the plateau boundaries.

## Features

- ✅ Parse multiline input format (plateau size, then pairs of lines per rover)
- ✅ Support for any number of rovers
- ✅ Execute commands sequentially per rover
- ✅ Output final positions in exact X Y D format
- ✅ Comprehensive input validation with helpful error messages
- ✅ Modern Angular UI with multiline and form input modes
- ✅ Full test coverage for core logic (parsing, movement, turning, bounds)

## Tech Stack

- **Backend**: ASP.NET Core 8.0 (C#)
- **Frontend**: Angular 19 (TypeScript)
- **Testing**: xUnit with FluentAssertions
- **API**: RESTful API with Swagger documentation

## Project Structure

```
MarsRover/
├── MarsRoverSolution/
│   ├── MarsRoverSolution/          # ASP.NET Core API
│   │   ├── Controllers/            # API endpoints
│   │   ├── Models/                 # Data models
│   │   ├── Services/               # Business logic
│   │   └── Program.cs              # Application entry point
│   └── MarsRoverSolution.Tests/    # Unit tests
└── mars-rover-ui/                  # Angular frontend
    └── src/
        └── app/
            ├── components/         # UI components
            └── services/          # API service
```

## Prerequisites

- **.NET 8.0 SDK** or later
- **Node.js** 18.x or later
- **npm** or **yarn**

## Building and Running

### Backend (ASP.NET Core)

1. Navigate to the backend directory:
   ```bash
   cd MarsRoverSolution/MarsRoverSolution
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

4. Run the API:
   ```bash
   dotnet run
   ```

   The API will be available at:
   - HTTPS: `https://localhost:7193`
   - HTTP: `http://localhost:5000` (or similar)
   - Swagger UI: `https://localhost:7193/swagger`

### Frontend (Angular)

1. Navigate to the frontend directory:
   ```bash
   cd mars-rover-ui
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   ng serve
   ```

   The application will be available at `http://localhost:4200`

### Running Tests

1. Navigate to the test project:
   ```bash
   cd MarsRoverSolution/MarsRoverSolution.Tests
   ```

2. Run all tests:
   ```bash
   dotnet test
   ```

   Or run with detailed output:
   ```bash
   dotnet test --verbosity normal
   ```

## API Endpoints

### POST `/api/rovers/simulate`

Simulates rover movements. Accepts either multiline input string or typed JSON.

**Request Body (Multiline Input):**
```json
{
  "input": "5 5\n1 2 N\nLMLMLMLMM\n3 3 E\nMMRMMRMRRM"
}
```

**Request Body (Typed JSON):**
```json
{
  "plateau": { "x": 5, "y": 5 },
  "rovers": [
    {
      "position": "1 2 N",
      "commands": "LMLMLMLMM"
    },
    {
      "position": "3 3 E",
      "commands": "MMRMMRMRRM"
    }
  ]
}
```

**Response:**
```json
{
  "results": ["1 3 N", "5 1 E"]
}
```

### POST `/api/rovers/execute`

Legacy endpoint for typed JSON only (same format as above).

## Input Format

### Multiline Format

The multiline input format follows this structure:
```
<plateau_width> <plateau_height>
<rover1_x> <rover1_y> <rover1_direction>
<rover1_commands>
<rover2_x> <rover2_y> <rover2_direction>
<rover2_commands>
...
```

**Example:**
```
5 5
1 2 N
LMLMLMLMM
3 3 E
MMRMMRMRRM
```

### Command Format

- **L**: Turn left (90 degrees counterclockwise)
- **R**: Turn right (90 degrees clockwise)
- **M**: Move forward one grid point

### Direction Format

- **N**: North
- **E**: East
- **S**: South
- **W**: West

## Example Usage

### Standard Example

**Input:**
```
5 5
1 2 N
LMLMLMLMM
3 3 E
MMRMMRMRRM
```

**Expected Output:**
```
1 3 N
5 1 E
```

### Multiple Rovers

**Input:**
```
10 10
0 0 N
MMRMM
5 5 S
LLMM
9 9 W
RRRR
```

**Expected Output:**
```
2 2 E
5 3 N
9 9 N
```

## Validation Rules

The system validates:

1. **Plateau**: Must have non-negative X and Y coordinates
2. **Rover Position**: 
   - Must be in format "X Y D" where X and Y are non-negative integers
   - D must be one of: N, E, S, W
   - Position must be within plateau bounds
3. **Commands**: Must only contain L, R, or M characters

## Error Handling

The API returns helpful error messages for:
- Invalid input format
- Out-of-bounds rover positions
- Invalid commands or directions
- Missing required fields

Errors are returned in the following format:
```json
{
  "error": "Invalid input",
  "details": "Rover X coordinate 6 exceeds plateau width 5."
}
```

## Testing

The test suite includes:

- ✅ Input parsing tests (multiline format, edge cases)
- ✅ Rover movement tests (all directions)
- ✅ Turning tests (left and right rotations)
- ✅ Boundary tests (preventing out-of-bounds movement)
- ✅ Validation tests (input validation rules)
- ✅ Edge cases (empty commands, multiple rovers, etc.)

Run tests with:
```bash
dotnet test
```

## Assumptions

1. **Plateau Coordinates**: The plateau is defined by its maximum X and Y coordinates (0-based indexing)
2. **Boundary Behavior**: Rovers cannot move outside the plateau boundaries (0 to max X, 0 to max Y)
3. **Command Execution**: Commands are executed sequentially for each rover
4. **Rover Independence**: Rovers operate independently and do not interact with each other
5. **Input Format**: The multiline input format expects exactly one plateau line, followed by pairs of lines (position + commands) for each rover

## Development

### Backend Development

- Services are organized by responsibility (parsing, validation, execution)
- Dependency injection is used throughout
- Error handling is centralized in controllers

### Frontend Development

- Angular standalone components
- Reactive forms for input handling
- Service layer for API communication
- Error display with user-friendly messages

## License

This project is provided as-is for demonstration purposes.

## Contributing

This is a demonstration project. For production use, consider:
- Adding collision detection between rovers
- Implementing rover-to-rover communication
- Adding persistence layer
- Implementing authentication/authorization
- Adding integration tests
- Setting up CI/CD pipeline

