using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PostProcessor.Core;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Analysis;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("GCode File Analyzer - Streaming Parallel Mode");
        Console.WriteLine("==============================================\n");

        var directory = @"D:\gcode-samples";

        if (!Directory.Exists(directory))
        {
            Console.WriteLine($"Directory not found: {directory}");
            return;
        }

        var files = Directory.GetFiles(directory, "*.gcode", SearchOption.TopDirectoryOnly);
        Console.WriteLine($"Analyzing {files.Length} GCode files in parallel\n");

        // Thread-safe aggregation structures
        var commandTypeCounts = new ConcurrentDictionary<string, long>();
        var gCodeCounts = new ConcurrentDictionary<int, long>();
        var mCodeCounts = new ConcurrentDictionary<int, long>();
        var klipperCommandCounts = new ConcurrentDictionary<string, long>();
        var klipperExamples = new ConcurrentDictionary<string, BaseKlipperCommand>();
        var unknownCommands = new ConcurrentDictionary<string, long>();

        long totalLines = 0;
        long totalBytes = 0;
        long totalCommands = 0;
        int filesProcessed = 0;
        int filesErrored = 0;
        var lockObj = new object();

        var startTime = DateTime.Now;

        // Parallel processing of files
        Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, file =>
        {
            try
            {
                var parser = new PostProcessor.App.SimpleGCodeParser(); // Thread-local parser
                var fileInfo = new FileInfo(file);
                var lines = File.ReadAllLines(file);

                long fileLineCount = lines.Length;
                long fileByteCount = fileInfo.Length;
                long fileCommandCount = 0;

                // Stream through commands without materializing
                foreach (var cmd in parser.Ingest(lines))
                {
                    fileCommandCount++;

                    // Aggregate by type
                    var typeName = cmd.GetType().Name;
                    commandTypeCounts.AddOrUpdate(typeName, 1, (_, count) => count + 1);

                    // Aggregate G-codes
                    if (cmd is StandardCommandGCode gCmd)
                    {
                        gCodeCounts.AddOrUpdate(gCmd.CommandNumber, 1, (_, count) => count + 1);
                    }
                    // Aggregate M-codes
                    else if (cmd is ExtendedCommandGCode mCmd)
                    {
                        mCodeCounts.AddOrUpdate(mCmd.CommandNumber, 1, (_, count) => count + 1);
                    }
                    // Aggregate Klipper commands
                    else if (cmd is BaseKlipperCommand klipperCmd)
                    {
                        klipperCommandCounts.AddOrUpdate(klipperCmd.CommandName, 1, (_, count) => count + 1);
                        // Store first example (if not already stored)
                        klipperExamples.TryAdd(klipperCmd.CommandName, klipperCmd);
                    }
                    // Aggregate unknown commands
                    else if (cmd is UnknownGCodeStatement unknownCmd)
                    {
                        var key = unknownCmd.OriginalStatement.Length > 50
                            ? unknownCmd.OriginalStatement.Substring(0, 50)
                            : unknownCmd.OriginalStatement;
                        unknownCommands.AddOrUpdate(key, 1, (_, count) => count + 1);
                    }
                }

                // Update totals (thread-safe)
                lock (lockObj)
                {
                    totalLines += fileLineCount;
                    totalBytes += fileByteCount;
                    totalCommands += fileCommandCount;
                    filesProcessed++;

                    if (filesProcessed % 10 == 0)
                    {
                        Console.WriteLine($"  Progress: {filesProcessed}/{files.Length} files ({filesProcessed * 100.0 / files.Length:F1}%)");
                    }
                }
            }
            catch (Exception ex)
            {
                lock (lockObj)
                {
                    filesErrored++;
                    Console.WriteLine($"  ERROR: {Path.GetFileName(file)}: {ex.Message}");
                }
            }
        });

        var elapsed = DateTime.Now - startTime;

        Console.WriteLine($"\n=== Summary ===");
        Console.WriteLine($"Total files processed: {filesProcessed}");
        Console.WriteLine($"Total files errored: {filesErrored}");
        Console.WriteLine($"Total lines: {totalLines:N0}");
        Console.WriteLine($"Total size: {totalBytes / 1024.0 / 1024.0:N2} MB");
        Console.WriteLine($"Total commands: {totalCommands:N0}");
        Console.WriteLine($"Processing time: {elapsed.TotalSeconds:F1}s");
        Console.WriteLine($"Throughput: {totalLines / elapsed.TotalSeconds:N0} lines/sec\n");

        // Display results
        Console.WriteLine("Command Types:");
        Console.WriteLine("==============");
        foreach (var kvp in commandTypeCounts.OrderByDescending(kvp => kvp.Value))
        {
            Console.WriteLine($"{kvp.Key,-40} {kvp.Value,10:N0} ({kvp.Value * 100.0 / totalCommands:F2}%)");
        }

        Console.WriteLine("\n\nStandard Commands (G-codes):");
        Console.WriteLine("============================");
        foreach (var kvp in gCodeCounts.OrderByDescending(kvp => kvp.Value).Take(20))
        {
            Console.WriteLine($"G{kvp.Key,-10} {kvp.Value,10:N0}");
        }

        Console.WriteLine("\n\nExtended Commands (M-codes):");
        Console.WriteLine("=============================");
        foreach (var kvp in mCodeCounts.OrderByDescending(kvp => kvp.Value).Take(20))
        {
            Console.WriteLine($"M{kvp.Key,-10} {kvp.Value,10:N0}");
        }

        Console.WriteLine("\n\nKlipper Commands:");
        Console.WriteLine("=================");
        foreach (var kvp in klipperCommandCounts.OrderByDescending(kvp => kvp.Value))
        {
            Console.WriteLine($"{kvp.Key,-30} {kvp.Value,10:N0}");

            // Show example with parameters
            if (klipperExamples.TryGetValue(kvp.Key, out var example) && example.Parameters.Any())
            {
                var paramStr = string.Join(" ", example.Parameters.Select(kvp => $"{kvp.Key}={kvp.Value}"));
                Console.WriteLine($"  Example: {example.CommandName} {paramStr}");
            }
        }

        Console.WriteLine("\n\nUnknown Commands:");
        Console.WriteLine("=================");
        foreach (var kvp in unknownCommands.OrderByDescending(kvp => kvp.Value).Take(20))
        {
            Console.WriteLine($"{kvp.Key,-50} {kvp.Value,10:N0}");
        }
    }
}
