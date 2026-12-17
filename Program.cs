//Console.WriteLine("Hello, World!");


using recursive_maze;



int Width = 20;
int Height = 10;

if (args.Length == 2 && int.TryParse(args[0], out var argWidth) && int.TryParse(args[1], out var argHeight))
{
	Width = argWidth;
	Height = argHeight;
}

var grid = MazeGenerator.Generate(Width, Height);

// MazeGenerator.Print(grid, Width, Height, false);
MazeGenerator.PrintBlocky(grid, Width, Height);

return;


Console.WriteLine("\n\n__________________\n\n");

Console.WriteLine(MazeGenerator.Log.ToString());
