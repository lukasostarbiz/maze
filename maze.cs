using System.Text;

namespace recursive_maze;

public static class MazeGenerator
{

	public static StringBuilder Log =  new StringBuilder();

	// cell has walls in each directio
	public class Cell
	{
		// each cell has walls in each direction
		// TOP, RIGHT, BOTTOM, LEFT
		public int[] Walls = [1, 1, 1, 1];
		public bool Traversed = false;

		public bool TopWall => Walls[0] == 1;
		public bool RightWall => Walls[1] == 1;
		public bool BottomWall => Walls[2] == 1;
		public bool LeftWall => Walls[3] == 1;
		
		public void DrillTop() => Walls[0] = 0;
		public void DrillRight() => Walls[1] = 0;
		public void DrillBottom() => Walls[2] = 0;
		public void DrillLeft() => Walls[3] = 0;
	}

	public static Cell[,] Generate(int width, int height)
	{
		var grid = new Cell[width, height];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				grid[i, j] = new Cell();
			}
		}
		DrillRecursively(grid,0,0,width,height);
		return grid;
	}

	private static void DrillRecursively(Cell[,] grid, int x, int y, int width, int height)
	{
		//I AM CURRENT
		//
		// try drilling in random direction
		// - if that cell is traversed, pick another direction
		// - if no valid dirs available, return
		// ???
		Log.AppendLine($"entering {x},{y}");
		grid[x, y].Traversed = true;

		//benerate random directions
		int[] dirs = {0, 1, 2, 3};
		Random.Shared.Shuffle(dirs);
		foreach (var dir in dirs)
		{
			switch (dir)
			{
				case 0:	// UP
					//check for  out od bounds or already traversed
					if (y - 1 < 0 || grid[x, y - 1].Traversed)
						break;
				
					// drill in next direction - tear down my wall in that direction and recurse in next cell
					grid[x, y].Walls[dir] = 0;
				
					//recurse into next cell
					DrillRecursively(grid, x, y - 1, width, height);
					break;
				case 1: // LEFT
					if(x + 1 >= width || grid[x + 1, y].Traversed)
						break;
					grid[x, y].Walls[dir] = 0;
				
					//recurse into next cell
					DrillRecursively(grid, x+1, y, width, height);
					break;
				case 2: // DOWN
					if(y + 1 >= height || grid[x, y + 1].Traversed) 
						break;
					grid[x, y].Walls[dir] = 0;
					DrillRecursively(grid, x, y+1, width, height);
					break;
				case 3: // RIGHT
					if(x - 1 < 0 || grid[x - 1, y].Traversed) 
						break;
					grid[x, y].Walls[dir] = 0;
					DrillRecursively(grid, x-1, y, width, height);
					break;
				default:
					break;
			}
		}

		Log.AppendLine($"exiting {x},{y}");
		
	}

	
	/// <summary>
	/// Print a maze. Ugly and shit but it works
	/// </summary>
	/// <param name="grid"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	public static void Print(Cell[,] grid, int width, int height) {
		// cell:
		// +--++--+
		// |  ||  |
		// +--++--+

		// not good, im duplicating left and right of inner cells. whatever
		for (int r = 0; r < width; r++)
		{
	
			//top of the cell
			for (int c = 0; c < height; c++)
			{
				var cell = grid[r, c];
				Console.Write("+");

				//top wall
				Console.Write(cell.TopWall ? "---" : "   ");
				Console.Write("+");
			}

			Console.WriteLine();

			//body of the cell
			for (var c = 0; c < height; c++)
			{
				var cell = grid[r, c];
				
				//left wall
				Console.Write(cell.LeftWall ? "|" : " ");

				// actual cell
				Console.Write($"{r},{c}");
				// Console.Write("  ");

				//right wall
				Console.Write(cell.RightWall ? "|" : " ");
			}

			Console.WriteLine();
		}

		//draw bottom of the last cells
		for (int c = 0; c < width; c++)
		{
			var cell = grid[height-1, c];
			Console.Write("+");

			//top wall
			Console.Write(cell.BottomWall ? "---" : "   ");
			Console.Write("+");
		}
	}

	public static void PrintCell(Cell cell)
	{
		//top wall
		Console.Write("+");
		Console.Write(cell.TopWall ? "--" : "  ");
		Console.Write("+");
		
		Console.WriteLine();
		
		//left wall
		Console.Write(cell.LeftWall ? "|" : " ");

		// actual cell
		Console.Write("  ");

		//right wall
		Console.Write(cell.RightWall ? "|" : " ");
		
		Console.WriteLine();
		
		//bottom wall
		Console.Write("+");
		Console.Write(cell.BottomWall ? "--" : "  ");
		Console.Write("+");

		
	}

}
