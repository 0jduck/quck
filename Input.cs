// Input.cs

// ---- file setup ----
// using
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// namespace
namespace App;

// ---- Input ----
public class Input
{
  // Read
  public async Task<string> Read()
	{
		Command command = new Command();
    List<string> matching = [];
		string input = "";
		Console.Write("> ");
		while (Program._running)
		{
			if (Console.KeyAvailable)
			{
				Suggest(matching, true);
				ConsoleKeyInfo key = Console.ReadKey(true);
				switch (key.Key)
        {
          case ConsoleKey.Enter:
					  Console.WriteLine("");
					  return input;
          case ConsoleKey.Tab:
					  if (matching.Count > 0)
					  {
					    Console.Write(matching[0][(input.Length-1)..]);
					    input = Command._prefix + matching[0];
				    }
            break;
          case ConsoleKey.Backspace:
					  if (input.Length > 0)
					  {
						  input = input[..^1];
						  Console.Write("\b \b");
					  }
            break;
          default: 
            if (key.KeyChar >= ' ' && key.KeyChar <= '~' )
            {
					    input += key.KeyChar;
					    Console.Write(key.KeyChar);
            }
            break;
        }
				matching = command.Matching(input);
				Suggest(matching);
			}
			else
			{
				await Task.Delay(10);
			}
		}
    return "";
  }
  // Suggest
	private void Suggest(List<string> matching, bool clear = false)
	{
		(int cursorX, int cursorY) = Console.GetCursorPosition();
		int windowHeight = Console.WindowHeight;
		int overflow = (cursorY + matching.Count) - (windowHeight - 1);
		if (overflow > 0)
		{
			Console.SetCursorPosition(0, windowHeight - 1);
			for (int i = 0; i < overflow; i++) Console.WriteLine();
			cursorY -= overflow;
		}
    int offset = 1;
    Console.SetCursorPosition(0, cursorY);
    foreach (string match in matching)
		{
			Console.SetCursorPosition(0, cursorY + offset);
			Console.Write(clear ? new string(' ', Console.WindowWidth) : match);
			offset++;
		}
		Console.SetCursorPosition(cursorX, cursorY);
	}
}
