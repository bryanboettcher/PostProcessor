using System;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;

class Program
{
    static void Main()
    {
        Console.WriteLine("Testing M201 SetMaxAccelerationCommand");
        Console.WriteLine("========================================");
        Console.WriteLine();

        // Test 1: All parameters
        var cmd1 = new ExtendedCommandGCode("M201 X1000 Y1000 Z100 E5000");
        var m201_1 = new SetMaxAccelerationCommand(cmd1);

        Console.WriteLine("Test 1 - All parameters:");
        Console.WriteLine($"  Input: M201 X1000 Y1000 Z100 E5000");
        Console.WriteLine($"  X={m201_1.X}, Y={m201_1.Y}, Z={m201_1.Z}, E={m201_1.E}");
        Console.WriteLine($"  Human: {m201_1.ToHumanReadableString()}");
        Console.WriteLine($"  Pass: {m201_1.X == 1000 && m201_1.Y == 1000 && m201_1.Z == 100 && m201_1.E == 5000}");
        Console.WriteLine();

        // Test 2: Only X
        var cmd2 = new ExtendedCommandGCode("M201 X2500");
        var m201_2 = new SetMaxAccelerationCommand(cmd2);

        Console.WriteLine("Test 2 - Only X:");
        Console.WriteLine($"  Input: M201 X2500");
        Console.WriteLine($"  X={m201_2.X}, Y={m201_2.Y}, Z={m201_2.Z}, E={m201_2.E}");
        Console.WriteLine($"  Human: {m201_2.ToHumanReadableString()}");
        Console.WriteLine($"  Pass: {m201_2.X == 2500 && m201_2.Y == null && m201_2.Z == null && m201_2.E == null}");
        Console.WriteLine();

        // Test 3: No parameters
        var cmd3 = new ExtendedCommandGCode("M201");
        var m201_3 = new SetMaxAccelerationCommand(cmd3);

        Console.WriteLine("Test 3 - No parameters:");
        Console.WriteLine($"  Input: M201");
        Console.WriteLine($"  X={m201_3.X}, Y={m201_3.Y}, Z={m201_3.Z}, E={m201_3.E}");
        Console.WriteLine($"  Human: {m201_3.ToHumanReadableString()}");
        Console.WriteLine($"  Pass: {m201_3.X == null && m201_3.Y == null && m201_3.Z == null && m201_3.E == null}");
        Console.WriteLine();

        // Test 4: Decimal values
        var cmd4 = new ExtendedCommandGCode("M201 X1234.56 Y1345.67");
        var m201_4 = new SetMaxAccelerationCommand(cmd4);

        Console.WriteLine("Test 4 - Decimal values:");
        Console.WriteLine($"  Input: M201 X1234.56 Y1345.67");
        Console.WriteLine($"  X={m201_4.X}, Y={m201_4.Y}, Z={m201_4.Z}, E={m201_4.E}");
        Console.WriteLine($"  Human: {m201_4.ToHumanReadableString()}");
        Console.WriteLine($"  Pass: {m201_4.X == 1234.56m && m201_4.Y == 1345.67m && m201_4.Z == null && m201_4.E == null}");
        Console.WriteLine();

        // Test 5: Command number
        Console.WriteLine("Test 5 - Command number:");
        Console.WriteLine($"  Command number: {m201_1.CommandNumber}");
        Console.WriteLine($"  Pass: {m201_1.CommandNumber == 201}");
        Console.WriteLine();

        Console.WriteLine("All manual tests completed!");
    }
}
