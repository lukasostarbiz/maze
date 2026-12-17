using System.ComponentModel;
using System.Text;

namespace recursive_maze;

public static class MazeGenerator
{
	#region WallDrawingConstants

	public const char TopLeft = '╔';
	public const char TopRight = '╗';
	public const char BottomLeft = '╚';
	public const char BottomRight = '╝';
	public const char Vertical = '║';
	public const char Horizontal = '═';
	public const char LeftT = '╠';
	public const char RightT = '╣';
	public const char TopT = '╦';
	public const char BottomT = '╩';
	public const char Cross = '╬';
	public const char Block = '█';

	#endregion


	public static StringBuilder Log = new StringBuilder();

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

		// start and stop otions
		public bool Start = false;
		public bool End = false;
		public int DistanceFromStart = 0;

		public bool TopWall => Walls[0] == 1;
		public bool RightWall => Walls[1] == 1;
		public bool BottomWall => Walls[2] == 1;
		public bool LeftWall => Walls[3] == 1;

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

	private class DistanceFromStart
	{
		public DistanceFromStart(int x, int y, int len)
		{
			this.x = x;
			this.y = y;
			this.length = len;
		}
		public DistanceFromStart()
		{
		}

		public int x = 0;
		public int y = 0;
		public int length = -1;
	}


	public static Cell[,] Generate(int width, int height)
	{
		var grid = new Cell[height, width];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				grid[i, j] = new Cell();
			}
		}

		DrillRecursively(grid, 0, 0, width, height);

		//clear up traversed flag
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				grid[i, j].Traversed = false;
			}
		}

		FindInterestingPath(grid, width, height, 0, 0);

		//drill exits
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				var cell = grid[i, j];
				//drill a random edge wall. i know both are on edge (start by design, end defined in FindInterestingPath)
				if (cell.Start || cell.End)
				{
					foreach (var direction in Enum.GetValues<EDirection>().Shuffle())
					{
						if ((direction == EDirection.Up && i == 0) ||
							(direction == EDirection.Down && i == height-1) ||
							(direction == EDirection.Right && j == width-1) ||
							(direction == EDirection.Left && i == 0))
							
						{
							cell.Drill(direction);
							break;
						}						
					}
				}
			}
		}
		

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
		var dirctions = Enum.GetValues<EDirection>().ToArray();
		Random.Shared.Shuffle(dirctions);

		int newX, newY;
		foreach (var direction in dirctions)
		{
			switch (direction)
			{
				case EDirection.Up: // UP
					newX = x - 1;
					newY = y;

					//check for out od bounds or already traversed
					if (!CoordIsValid(newX, newY, width, height) || grid[newX, newY].Traversed)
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
					newY = y + 1;
					if (!CoordIsValid(newX, newY, width, height) || grid[newX, newY].Traversed)
						break;

					grid[x, y].Drill(EDirection.Right);
					grid[newX, newY].Drill(EDirection.Left);

					Log.AppendLine($"from {x},{y} going {Enum.GetName(direction)} to {newX},{newY}");
					DrillRecursively(grid, newX, newY, width, height);
					break;
				case EDirection.Down: // DOWN
					newX = x + 1;
					newY = y;

					if (!CoordIsValid(newX, newY, width, height) || grid[newX, newY].Traversed)
						break;

					// drill this to next, and next from this
					grid[x, y].Drill(EDirection.Down);
					grid[newX, newY].Drill(EDirection.Up);

					Log.AppendLine($"from {x},{y} going {Enum.GetName(direction)} to {newX},{newY}");
					DrillRecursively(grid, newX, newY, width, height);
					break;
				case EDirection.Left: // LEFT
					newX = x;
					newY = y - 1;

					if (!CoordIsValid(newX, newY, width, height) || grid[newX, newY].Traversed)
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

	private static void FindInterestingPath(Cell[,] grid, int width, int height, int startX, int startY)
	{
		//not using max path, but ill leave it here
		var maxPath = new DistanceFromStart();

		// var cellDistances = new List<MazePath>();

		void FindDistanceFromStart(Cell[,] grid, int width, int height, int x, int y, DistanceFromStart p)
		{
			p.x = x;
			p.y = y;
			p.length++;

			grid[x, y].Traversed = true;
			grid[x, y].DistanceFromStart = p.length;

			// cellDistances.Add(new MazePath(x,y,p.length));

			if (p.length > maxPath.length)
			{
				maxPath.x = x;
				maxPath.y = y;
				maxPath.length = p.length;
			}


			int newX, newY;
			foreach (var dir in Enum.GetValues<EDirection>())
			{
				switch (dir)
				{
					case EDirection.Up: // UP
						newX = x - 1;
						newY = y;

						//if coords are valid and i can actually go that way...
						if (!CoordIsValid(newX, newY, width, height) ||
							grid[x, y].TopWall ||
							grid[newX, newY].Traversed)
							break;

						// otherwise, get in
						FindDistanceFromStart(grid, width, height, newX, newY, p);
						p.length--;
						break;
					case EDirection.Right: // RIGHT
						newX = x;
						newY = y + 1;

						if (!CoordIsValid(newX, newY, width, height) ||
							grid[x, y].RightWall ||
							grid[newX, newY].Traversed)
							break;

						// otherwise, get in
						FindDistanceFromStart(grid, width, height, newX, newY, p);
						p.length--;
						break;
					case EDirection.Down: // DOWN
						newX = x + 1;
						newY = y;
						if (!CoordIsValid(newX, newY, width, height) ||
							grid[x, y].BottomWall ||
							grid[newX, newY].Traversed)
							break;

						// otherwise, get in
						FindDistanceFromStart(grid, width, height, newX, newY, p);
						p.length--;
						break;
					case EDirection.Left: // LEFT
						newX = x;
						newY = y - 1;
						if (!CoordIsValid(newX, newY, width, height) ||
							grid[x, y].LeftWall ||
							grid[newX, newY].Traversed)
							break;

						// otherwise, get in
						FindDistanceFromStart(grid, width, height, newX, newY, p);
						p.length--;
						break;
					default:
						break;
				}

			}
		}

		//define start
		grid[startX, startY].Start = true;

		FindDistanceFromStart(grid, width, height, startX, startY, new DistanceFromStart());


		//now find longest path to a wall - iterate through all cells, if it's a wall, check distance form start
		Cell farthestOne = grid[0, 0];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				// consider only edge cells. 
				if ((i == 0 ||
					 j == 0 ||
					 j == width - 1 ||
					 i == height - 1) &&
					 grid[i, j].DistanceFromStart >= farthestOne.DistanceFromStart)
				{
					farthestOne = grid[i, j];
				}
			}
		}
		farthestOne.End = true;

		// grid[maxPath.x, maxPath.y].End = true;


	}
	
	// make sure the coords are valid
	private static bool CoordIsValid(int x, int y, int width, int height)
	{
		return (x >= 0) &&
			   (y >= 0) &&
			   (x < height) &&
			   (y < width);
	}


	/// <summary>
	/// Print a maze. works
	/// </summary>
	/// <param name="grid"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	public static void Print(Cell[,] grid, int width, int height, bool showDistances = false)
	{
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
				if (cell.Start)
				{
					Console.Write($"A ");
				}
				else if (cell.End)
				{
					Console.Write($" E");
				}
				else
				{
					if (showDistances)
					{
						if (cell.DistanceFromStart < 10)
						{
							Console.Write($"{cell.DistanceFromStart} ");
						}
						else
						{
							Console.Write($"{cell.DistanceFromStart}");
						}
					}
					else
					{
						Console.Write($"  ");
					}

				}


				//right wall
				Console.Write(cell.RightWall ? "|" : " ");
			}

			Console.WriteLine();
		}

		//draw bottom of the last cells
		for (int c = 0; c < width; c++)
		{
			var cell = grid[height - 1, c];
			Console.Write("+");

			//top wall
			Console.Write(cell.BottomWall ? "--" : "  ");
			Console.Write("+");
		}
		
		Console.WriteLine();
	}

	
	public static void PrintBlocky(Cell[,] grid, int width, int height)
	{
		for (int r = 0; r < height; r++)
		{
			//top of the cell
			for (int c = 0; c < width; c++)
			{
				var cell = grid[r, c];

				// corner
				Console.Write(Block);
				
				//top wall
				Console.Write(cell.TopWall ? $"{Block}{Block}{Block}" : "   ");
				
				//corner
				if ( c == width-1)
				{
					Console.Write(Block);
				}
			}

			Console.WriteLine();

			//body of the cell
			for (var c = 0; c < width; c++)
			{
				var cell = grid[r, c];

				//left wall
				Console.Write(cell.LeftWall ? Block : " ");

				// actual cell
				if (cell.Start)
				{
					// Console.Write($"-A-");
					Console.Write($"   ");
				}
				else if(cell.End)
				{
					// Console.Write($"-E-");
					Console.Write($"   ");
				}
				else
				{
					// Console.Write($"---");
					Console.Write($"   ");
				}

				//right wall, only on last column
				if (c == width-1)
				{
					Console.Write(cell.RightWall ? Block : " ");	
				}
			}

			Console.WriteLine();
		}

		//draw bottom of the last cells
		for (int c = 0; c < width; c++)
		{
			var cell = grid[height - 1, c];
			Console.Write(Block);
			
			

			// wall
			Console.Write(cell.BottomWall ? $"{Block}{Block}{Block}" : "   ");
			 
			if (c == width-1)
			{
				Console.Write(Block);
			}
		}
		
		Console.WriteLine();
	}

	// for debugging purposes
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
