//Console.WriteLine("Hello, World!");


using recursive_maze;

int Width = 3;
int Height = 3;


MazeGenerator.PrintCell(new MazeGenerator.Cell());
Console.WriteLine("\n__________________");

var c = new MazeGenerator.Cell();
c.DrillTop();
MazeGenerator.PrintCell(c);
Console.WriteLine("\n__________________");

c = new MazeGenerator.Cell();
c.DrillRight();
MazeGenerator.PrintCell(c);
Console.WriteLine("\n__________________");

c = new MazeGenerator.Cell();
c.DrillBottom();
MazeGenerator.PrintCell(c);
Console.WriteLine("\n__________________");

c = new MazeGenerator.Cell();
c.DrillLeft();
MazeGenerator.PrintCell(c);


return;



var grid = MazeGenerator.Generate(Width, Height);

MazeGenerator.Print(grid, Width, Height);

Console.WriteLine("");
Console.WriteLine(MazeGenerator.Log.ToString());