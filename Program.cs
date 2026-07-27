// Program.cs

// ---- file setup ----
// using
using System;
using System.Threading.Tasks;

// namespace
namespace App;

// ---- Program ----
//
public class Program
{
  // varibales
	public static bool _running = true;
	public static bool _debug = false;
  // Main
	public static async Task Main(string[] args)
	{
    if (args.Contains("-d") || args.Contains("--debug")) _debug = true;
		Start.Setup();
		await Start.Loop();
	}
  // Start
	private class Start
	{
    // Setup
		public static void Setup()
		{
			Console.CancelKeyPress += (sender, e) =>
			{
				e.Cancel = true;
				Console.Write("^C");
				_running = false;
			};
		}
    // Loop
		public static async Task Loop()
		{
      Input input = new Input();
			Command command = new Command();
      string user;
      string reply;
      while (_running)
			{
        user = await input.Read();
        if (_debug) Console.WriteLine("User: " + user);
        if (user.StartsWith(Command._prefix)) reply = command.Run(user);
        else reply = "Unknow operation";
        if (_running) Console.WriteLine(reply);
      }
		}
	}
}
