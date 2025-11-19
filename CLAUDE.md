# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

PostProcessor is a .NET 8 GCode parser and post-processor designed to parse, transform, and stream GCode commands for CNC machines and 3D printers. The architecture uses a pipeline pattern where GCode text is parsed into strongly-typed objects and then processed through a chain of streamers that can transform, analyze, or modify commands.

## Build and Test Commands

```bash
# Build the entire solution
dotnet build PostProcessor.sln

# Build specific projects
dotnet build PostProcessor.Core/PostProcessor.Core.csproj
dotnet build PostProcessor.App/PostProcessor.App.csproj

# Run all tests
dotnet test PostProcessor.Tests/PostProcessor.Tests.csproj

# Run specific test class
dotnet test PostProcessor.Tests/PostProcessor.Tests.csproj --filter "FullyQualifiedName~GCodeParameterParser_Tests"

# Run the application
dotnet run --project PostProcessor.App/PostProcessor.App.csproj
```

## Architecture

### Three-Layer Design

1. **PostProcessor.Core** - Core library containing:
   - GCode parsing logic
   - Command object model hierarchy
   - Streaming pipeline infrastructure

2. **PostProcessor.App** - Console application host:
   - Uses Lamar for dependency injection (auto-scans for interface implementations)
   - Microsoft.Extensions.Hosting for application lifecycle
   - CommandLineParser for CLI argument parsing

3. **PostProcessor.Tests** - NUnit test suite using FluentAssertions

### Core Concepts

#### GCode Object Hierarchy

All GCode statements inherit from `GenericGCodeStatement` (Core/GCodes/Core/GenericGCodeStatement.cs):

- `GenericGCodeStatement` - Base for all GCode entries
  - `BaseGCodeCommand` - Parses `[char][digits][parameters]` format (e.g., G1 X10 Y20)
    - `StandardCommandGCode` - G commands (geometry)
    - `ExtendedCommandGCode` - M commands (machine control)
    - Specialized command types:
      - `RapidMoveCommand`, `InterpolatedMoveCommand` (motion)
      - `SetAbsoluteMotionCommand`, `SetRelativeMotionCommand` (configuration)
      - `SetMarlinFirmwareCommand` (firmware-specific)
  - `GCodeComment` - Lines starting with `;`
  - `GCodeBlankLine` - Empty lines
  - `UnknownGCodeStatement` - Unrecognized commands

#### Parameter Parsing

`BaseGCodeCommand` (Core/GCodes/Core/BaseGCodeCommand.cs:63-109) contains critical parameter parsing logic that:
- Extracts command number from `[char][digits]` prefix
- Splits remaining text into parameter tokens (e.g., "X10", "Y20")
- Handles both spaced (`G1 X10 Y20`) and compact (`G1X10Y20`) formats
- Preserves trailing comments starting with `;`
- Returns parameters as `IReadOnlyList<string>`

**Important**: Parameter parsing is performance-critical and has comprehensive test coverage. Changes require tests in `GCodeParameterParser_Tests.cs`.

#### Streamer Pipeline Pattern

GCode processing uses a chain-of-responsibility pattern via `IGCodeStreamer`:

```csharp
IEnumerable<GenericGCodeStatement> Process(IEnumerable<GenericGCodeStatement> input)
```

Streamers inherit from `BaseGCodeStreamer` (Core/Streaming/BaseGCodeStreamer.cs):
- Override `Handle()` to process specific command types
- Return `null` to forward commands unchanged
- Return transformed commands to modify the stream
- Can yield multiple commands from a single input

**Existing Streamers**:
- `MotionAwareGCodeStreamer` - Converts G0/G1 into `RapidMoveCommand`/`InterpolatedMoveCommand`
- `ConfigurationAwareGCodeStreamer` - Converts G20/G21, G90/G91, M83/M84 into typed configuration commands
- `MarlinSpecificGCodeStreamer` - Handles Marlin firmware-specific commands
- `OtherRandomCodesGCodeStreamer` - Handles miscellaneous commands (e.g., G4 dwell)

#### Parser Implementation

`SimpleGCodeParser` (App/SimpleGCodeParser.cs) implements `IGCodeParser`:
- Uses predicate/factory pattern to match input strings to command types
- Processes input in order of specificity
- Falls back to `UnknownGCodeStatement` for unrecognized commands
- Trims whitespace before processing

### Dependency Injection with Lamar

The application uses Lamar's convention-based registration (Program.cs:31-35):
```csharp
conf.Scan(scan =>
{
    scan.SingleImplementationsOfInterface();
    scan.AssembliesFromApplicationBaseDirectory();
});
```

This auto-registers any single implementation of an interface (e.g., `SimpleGCodeParser` → `IGCodeParser`).

**Important**: When creating new streamers or parsers:
- Implement the appropriate interface (`IGCodeStreamer`, `IGCodeParser`)
- Ensure only one implementation exists per interface (or use manual registration)
- No explicit registration needed for single implementations

## Testing Strategy

Tests use NUnit with FluentAssertions and follow the "nested class per scenario" pattern:

```csharp
[TestFixture]
public class GCodeParameterParser_Tests
{
    public class When_parsing_a_command_with_no_parameters : GCodeParameterParser_Tests
    {
        [Test]
        public void It_should_have_correct_parameter_count() => Output.Should().BeEmpty();
    }
}
```

This pattern:
- Groups related test scenarios
- Uses inheritance to share setup/teardown
- Produces readable test names: "When_parsing_a_command_with_no_parameters It_should_have_correct_parameter_count"

## Key Design Patterns

1. **Pipeline/Chain of Responsibility**: Streamers process commands in sequence
2. **Factory Pattern**: Parser uses predicate/factory tuples to instantiate commands
3. **Immutable Value Objects**: GCode statements are immutable after construction
4. **Template Method**: `BaseGCodeStreamer` defines processing flow, derived classes implement `Handle()`

## Adding New Features

### Adding a New GCode Command Type

1. Create class inheriting from appropriate base (`BaseGCodeCommand`, `GenericGCodeStatement`)
2. Implement constructor taking `string` or parent command type
3. Override `ToHumanReadableString()` for diagnostics
4. Add factory to `SimpleGCodeParser.Builders` if parsing from text
5. Add test cases covering parsing and behavior

### Adding a New Streamer

1. Create class inheriting from `BaseGCodeStreamer` and implementing `IGCodeStreamer`
2. Override `Handle()` to process specific command types
3. Return `null` to pass through unhandled commands
4. Yield transformed commands to modify the stream
5. Add to processing pipeline (implementation TBD in ProcessorApp)
6. Add tests using the nested class pattern

## Current State

The codebase is in active development. `ProcessorApp.RunAsync()` is currently a stub. The infrastructure for parsing and streaming is complete, but the orchestration of the full pipeline is not yet implemented.

## Code Style Notes

- Uses C# 8+ features: nullable reference types enabled, implicit usings
- Pattern matching extensively used in streamers (e.g., `cmd is StandardCommandGCode { CommandNumber: 0 or 1 }`)
- LINQ-based streaming for memory efficiency
- Span-based parsing in `BaseGCodeCommand` for performance
