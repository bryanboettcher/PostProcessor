#r "PostProcessor.Core/bin/Debug/net8.0/PostProcessor.Core.dll"

using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;

// Test M201 with all parameters
var cmd1 = new ExtendedCommandGCode("M201 X1000 Y1000 Z100 E5000");
var m201_1 = new SetMaxAccelerationCommand(cmd1);

Console.WriteLine($"Test 1 - All parameters:");
Console.WriteLine($"  X={m201_1.X}, Y={m201_1.Y}, Z={m201_1.Z}, E={m201_1.E}");
Console.WriteLine($"  Human: {m201_1.ToHumanReadableString()}");
Console.WriteLine($"  Expected: X=1000, Y=1000, Z=100, E=5000");
Console.WriteLine($"  Pass: {m201_1.X == 1000 && m201_1.Y == 1000 && m201_1.Z == 100 && m201_1.E == 5000}");
Console.WriteLine();

// Test M201 with only X
var cmd2 = new ExtendedCommandGCode("M201 X2500");
var m201_2 = new SetMaxAccelerationCommand(cmd2);

Console.WriteLine($"Test 2 - Only X:");
Console.WriteLine($"  X={m201_2.X}, Y={m201_2.Y}, Z={m201_2.Z}, E={m201_2.E}");
Console.WriteLine($"  Human: {m201_2.ToHumanReadableString()}");
Console.WriteLine($"  Expected: X=2500, Y=null, Z=null, E=null");
Console.WriteLine($"  Pass: {m201_2.X == 2500 && m201_2.Y == null && m201_2.Z == null && m201_2.E == null}");
Console.WriteLine();

// Test M201 with no parameters
var cmd3 = new ExtendedCommandGCode("M201");
var m201_3 = new SetMaxAccelerationCommand(cmd3);

Console.WriteLine($"Test 3 - No parameters:");
Console.WriteLine($"  X={m201_3.X}, Y={m201_3.Y}, Z={m201_3.Z}, E={m201_3.E}");
Console.WriteLine($"  Human: {m201_3.ToHumanReadableString()}");
Console.WriteLine($"  Expected: all null");
Console.WriteLine($"  Pass: {m201_3.X == null && m201_3.Y == null && m201_3.Z == null && m201_3.E == null}");
Console.WriteLine();

// Test M201 with decimal values
var cmd4 = new ExtendedCommandGCode("M201 X1234.56 Y1345.67");
var m201_4 = new SetMaxAccelerationCommand(cmd4);

Console.WriteLine($"Test 4 - Decimal values:");
Console.WriteLine($"  X={m201_4.X}, Y={m201_4.Y}, Z={m201_4.Z}, E={m201_4.E}");
Console.WriteLine($"  Human: {m201_4.ToHumanReadableString()}");
Console.WriteLine($"  Expected: X=1234.56, Y=1345.67, Z=null, E=null");
Console.WriteLine($"  Pass: {m201_4.X == 1234.56m && m201_4.Y == 1345.67m && m201_4.Z == null && m201_4.E == null}");
Console.WriteLine();

Console.WriteLine("All manual tests completed!");
