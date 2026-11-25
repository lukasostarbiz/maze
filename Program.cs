//Console.WriteLine("Hello, World!");


using recursive_maze;

int Width = 10;
int Height = 10;

var grid = MazeGenerator.Generate(Width, Height);

MazeGenerator.Print(grid, Width, Height);
