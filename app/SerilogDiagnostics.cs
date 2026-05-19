using Serilog;
using Serilog.Core;
using Serilog.Core.Pipeline;
using System.Reflection;

namespace No1.FaraBank.Api;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "Pending")]
public static class SerilogDiagnostics
{
	public static void PrintSinks() {
		var logger = Log.Logger;

		Console.WriteLine("=== Serilog Sinks ===");

		// Case 2: Serilog is configured → Logger
		if (logger is Logger concreteLogger) {
			PrintLoggerSinks(concreteLogger);
			return;
		}

		Console.WriteLine($"Unknown logger type: {logger.GetType().FullName}");
	}

	private static void PrintLoggerSinks(Logger logger) {
		var sinkField = typeof(Logger).GetField("_sink", BindingFlags.NonPublic | BindingFlags.Instance);
		var rootSink = sinkField?.GetValue(logger);

		if (rootSink == null) {
			Console.WriteLine("No sinks found.");
			return;
		}

		PrintSinkRecursive(rootSink, 0);
	}

	private static void PrintSinkRecursive(object sink, int indent) {
		var prefix = new string(' ', indent * 2);
		Console.WriteLine($"{prefix}- {sink.GetType().Name}");

		// Handle aggregate sinks
		var sinksField = sink.GetType().GetField("_sinks", BindingFlags.NonPublic | BindingFlags.Instance);
		if (sinksField?.GetValue(sink) is IEnumerable<object> innerSinks) {
			foreach (var child in innerSinks) {
				PrintSinkRecursive(child, indent + 1);
			}
		}
	}
}