//Console.WriteLine("Hello, World!");


using recursive_maze;

#if false
MazeGenerator.PrintCell(new MazeGenerator.Cell());
Console.WriteLine("\n__________________");

var c = new MazeGenerator.Cell();
c.DrillUp();
MazeGenerator.PrintCell(c);
Console.WriteLine("\n__________________");

c = new MazeGenerator.Cell();
c.DrillRight();
MazeGenerator.PrintCell(c);
Console.WriteLine("\n__________________");

c = new MazeGenerator.Cell();
c.DrillDown();
MazeGenerator.PrintCell(c);
Console.WriteLine("\n__________________");

c = new MazeGenerator.Cell();
c.DrillLeft();
MazeGenerator.PrintCell(c);

return;
#endif


int Width = 30;
int Height = 10;



var grid = MazeGenerator.Generate(Width, Height);

 MazeGenerator.Print(grid, Width, Height);

return;


Console.WriteLine("\n\n__________________\n\n");

Console.WriteLine(MazeGenerator.Log.ToString());

Console.WriteLine("\n\n__________________\n\n");
// Console.WriteLine(MazeGenerator.Log.ToString());

for (int i = 0; i < Height; i++)
{
    for (int j = 0; j < Width; j++)
    {
        Console.WriteLine($"Cell {i},{j}");
        MazeGenerator.PrintCell(grid[i, j]);
        Console.WriteLine("\n");
    }

}
