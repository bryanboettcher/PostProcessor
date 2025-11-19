// Simple test script to verify M420 implementation
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Configuration;

// Test 1: M420 S1 (enable)
var cmd1 = new ExtendedCommandGCode("M420 S1");
var bedLevel1 = new BedLevelingStateCommand(cmd1);
Console.WriteLine($"Test 1: {bedLevel1.ToHumanReadableString()}");
Console.WriteLine($"  S={bedLevel1.S}, Z={bedLevel1.Z}");

// Test 2: M420 S0 (disable)
var cmd2 = new ExtendedCommandGCode("M420 S0");
var bedLevel2 = new BedLevelingStateCommand(cmd2);
Console.WriteLine($"\nTest 2: {bedLevel2.ToHumanReadableString()}");
Console.WriteLine($"  S={bedLevel2.S}, Z={bedLevel2.Z}");

// Test 3: M420 S1 Z10 (enable with fade)
var cmd3 = new ExtendedCommandGCode("M420 S1 Z10");
var bedLevel3 = new BedLevelingStateCommand(cmd3);
Console.WriteLine($"\nTest 3: {bedLevel3.ToHumanReadableString()}");
Console.WriteLine($"  S={bedLevel3.S}, Z={bedLevel3.Z}");

// Test 4: M420 Z10.5 (only fade)
var cmd4 = new ExtendedCommandGCode("M420 Z10.5");
var bedLevel4 = new BedLevelingStateCommand(cmd4);
Console.WriteLine($"\nTest 4: {bedLevel4.ToHumanReadableString()}");
Console.WriteLine($"  S={bedLevel4.S}, Z={bedLevel4.Z}");

// Test 5: M420 (no parameters)
var cmd5 = new ExtendedCommandGCode("M420");
var bedLevel5 = new BedLevelingStateCommand(cmd5);
Console.WriteLine($"\nTest 5: {bedLevel5.ToHumanReadableString()}");
Console.WriteLine($"  S={bedLevel5.S}, Z={bedLevel5.Z}");

Console.WriteLine("\nAll tests completed!");
