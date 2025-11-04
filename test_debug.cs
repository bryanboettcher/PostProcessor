using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.MotorControl;

var input = "M84 X Y Z E";
var extCmd = new ExtendedCommandGCode(input);
var disableCmd = new DisableMotorsAltCommand(extCmd);

Console.WriteLine($"Input: {input}");
Console.WriteLine($"Parameters: {string.Join(", ", extCmd.Parameters)}");
Console.WriteLine($"X: {disableCmd.X}, Y: {disableCmd.Y}, Z: {disableCmd.Z}, E: {disableCmd.E}");
