using System.ComponentModel;
using System.Text;

namespace recursive_maze;

public static class MazeGenerator
{

	public static StringBuilder Log =  new StringBuilder();
	
	public enum EDirection
	{
		Up = 0,
		Right,
		Down,
		Left
	};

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

		// public void DrillUp() => Walls[0] = 0;
		// public void DrillRight() => Walls[1] = 0;
		// public void DrillDown() => Walls[2] = 0;
		// public void DrillLeft() => Walls[3] = 0;

		public void Drill(EDirection direction)
		{
			switch (direction)
			{
				case EDirection.Up:
					Walls[0] = 0;
					break;
				case EDirection.Right:
					Walls[1] = 0;
					break;
				case EDirection.Down:
					Walls[2] = 0;
					break;
				case EDirection.Left:
					Walls[3] = 0;
					break;
			}
		}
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

	/// <summary>
	/// Done. Creates a maze WITHOUT exit
	/// </summary>
	/// <param name="grid"></param>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	private static void DrillRecursively(Cell[,] grid, int x, int y, int width, int height)
	{
		//I AM CURRENT
		//
		// try drilling in random direction
		// - if that cell is traversed, pick another direction
		// - if no valid dirs available, return
		// ???
		// Log.AppendLine($"entering {x},{y}");
		grid[x, y].Traversed = true;

		//benerate random directions
		var dirctions =  Enum.GetValues<EDirection>().ToArray();
		Random.Shared.Shuffle(dirctions);

		int newX, newY;
		foreach (var direction in dirctions)
		{
			switch (direction)
			{
				case EDirection.Up:	// UP
					newX = x-1;
					newY = y;

					//check for out od bounds or already traversed
					if (!CoordValid(newX, newY, width, height) || grid[newX, newY].Traversed)
						break;

					// drill this to next, and next from this
					grid[x, y].Drill(EDirection.Up);
					grid[newX, newY].Drill(EDirection.Down);


					//recurse into next cell
					Log.AppendLine($"from {x},{y} going {Enum.GetName(direction)} to {newX},{newY}");
					DrillRecursively(grid, newX, newY, width, height);
					break;
				case EDirection.Right: // RIGHT
					newX = x;
					newY = y+1;
					if (!CoordValid(newX, newY, width, height) || grid[newX, newY].Traversed)
						break;
					
					//grid[x, y].Walls[dir] = 1;
					grid[x, y].Drill(EDirection.Right);
					grid[newX, newY].Drill(EDirection.Left);
					
					//recurse into next cell
					Log.AppendLine($"from {x},{y} going {Enum.GetName(direction)} to {newX},{newY}");
					DrillRecursively(grid, newX, newY, width, height);
					break;
				case EDirection.Down: // DOWN
					newX = x+1;
					newY = y;

					if (!CoordValid(newX, newY, width, height) || grid[newX, newY].Traversed)
						break;
					
					// drill this to next, and next from this
					grid[x, y].Drill(EDirection.Down);
					grid[newX, newY].Drill(EDirection.Up);

					Log.AppendLine($"from {x},{y} going {Enum.GetName(direction)} to {newX},{newY}");
					DrillRecursively(grid, newX, newY, width, height);
					break;
				case EDirection.Left: // LEFT
					newX = x;
					newY = y-1;

					if (!CoordValid(newX, newY, width, height) || grid[newX, newY].Traversed)
						break;
					
					// drill this to next, and next from this
					grid[x, y].Drill(EDirection.Left);
					grid[newX, newY].Drill(EDirection.Right);
					
					Log.AppendLine($"from {x},{y} going {Enum.GetName(direction)} to {newX},{newY}");
					DrillRecursively(grid, newX, newY, width, height);
					break;
				default:
					break;
			}
		}

		Log.AppendLine($"exiting {x},{y}");

	}

	// make sure the coords are valid
	private static bool CoordValid(int x, int y, int width, int height)
	{
		return (x >= 0) &&
		       (y >= 0) &&
		       (x < width) &&
		       (y < height);
	}


	/// <summary>
	/// Print a maze. works
	/// </summary>
	/// <param name="grid"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	public static void Print(Cell[,] grid, int width, int height) {
		// cell:
		// +--++--+
		// |  ||  |
		// +--++--+

		// var grid = TransposeMatrix(maze, width, height);
		// not good, im duplicating left and right of inner cells. whatever
		for (int r = 0; r < height; r++)
		{

			//top of the cell
			for (int c = 0; c < width; c++)
			{
				var cell = grid[r, c];
				Console.Write("+");

				//top wall
				Console.Write(cell.TopWall ? "--" : "  ");
				Console.Write("+");
			}

			Console.WriteLine();

			//body of the cell
			for (var c = 0; c < width; c++)
			{
				var cell = grid[r, c];

				//left wall
				Console.Write(cell.LeftWall ? "|" : " ");

				// actual cell
				// Console.Write($"{r},{c}");
				Console.Write("  ");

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
			Console.Write(cell.BottomWall ? "--" : "  ");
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
