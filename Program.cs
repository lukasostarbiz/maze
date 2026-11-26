//Console.WriteLine("Hello, World!");


using recursive_maze;


// MazeGenerator.PrintCell(new MazeGenerator.Cell());
// Console.WriteLine("\n__________________");

// var c = new MazeGenerator.Cell();
// c.DrillTop();
// MazeGenerator.PrintCell(c);
// Console.WriteLine("\n__________________");

// c = new MazeGenerator.Cell();
// c.DrillRight();
// MazeGenerator.PrintCell(c);
// Console.WriteLine("\n__________________");

// c = new MazeGenerator.Cell();
// c.DrillBottom();
// MazeGenerator.PrintCell(c);
// Console.WriteLine("\n__________________");

// c = new MazeGenerator.Cell();
// c.DrillLeft();
// MazeGenerator.PrintCell(c);



// return;

int Width = 3;
int Height = 3;



var grid = MazeGenerator.Generate(Width, Height);

MazeGenerator.Print(grid, Width, Height);

Console.WriteLine("\n\n__________________\n\n");

Console.WriteLine(MazeGenerator.Log.ToString());

Console.WriteLine("\n\n__________________\n\n");
// Console.WriteLine(MazeGenerator.Log.ToString());

for(int i=0; i<Width; i++)
{
    for(int j=0; j<Height; j++)
    {
        Console.WriteLine($"Cell {i},{j}");
        MazeGenerator.PrintCell(grid[i,j]);
        Console.WriteLine("\n");
    }
 
}