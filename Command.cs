// Command.cs

// --- file setup ----
// using
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

// namespace
namespace App;

// ---- Command ----
public class Command
{
  // variables
	public static string _prefix = "/";
  public static List<string> _commands = ["help", "bye", "debug", "desktop"];
  // Matching
	public List<string> Matching(string input)
	{
    if (input.StartsWith(_prefix)) input = input[_prefix.Length..];
		List<string> matching = [];
    foreach (string command in _commands)
		{
			if (command.StartsWith(input))
			{
				matching.Add(command);
			}
		}
		return matching;
	}
  // Run
	public string Run(string input)
	{
		if (input.StartsWith(_prefix)) input = input[_prefix.Length..];
    switch (input)
    {
      case "help":
        return "quck, a CLI\n"+
        "\nFlags:\n"+
        "-d --debug Runs with debug on by defualt\n"+
        "\nCommands:\n"+
        "/help - displays this message\n"+
        "/bye - exits the program\n"+
        "/debug - toggels debug\n"+
        "/desktop - runs startx\n";
      case "bye":
			  if (Program._debug) Console.WriteLine("Shuting down");
        Program._running = false;
        return "";
      case "debug":
        Program._debug = !Program._debug;
        return "Debug: " + Program._debug;
      case "desktop":
		  	return Bash("startx");
      default:
        return "Unknown command";
    }
  }
  // Bash
	private string Bash(string run)
	{
		Console.WriteLine("Running: " + run);
		Process process = new Process();
		process.StartInfo.FileName = "bash";
		process.StartInfo.Arguments = "-c \"" + run + " > /tmp/quck-bash.log 2>&1\"";
		process.Start();
		process.WaitForExit();
		return "\nFinished running, logs at /tmp/quck-bash.log";
	}
}
