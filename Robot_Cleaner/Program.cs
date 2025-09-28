using System;

namespace CleanerApplication
{
    public interface ICleaningStrategy
    {
        void Clean(Robot robot, Map map);
    }

    public class S_PatternStrategy : ICleaningStrategy
    {
        public void Clean(Robot robot, Map map)
        {
            int direction = 1;
            for (int row = 0; row < map.Height; row++)
            {
                if (direction == 1)
                {
                    for (int col = 0; col < map.Width; col++)
                        robot.MoveTo(col, row, map);
                }
                else
                {
                    for (int col = map.Width - 1; col >= 0; col--)
                        robot.MoveTo(col, row, map);
                }
                direction *= -1;
            }
        }
    }

    public class RandomPathStrategy : ICleaningStrategy
    {
        private Random random = new Random();

        public void Clean(Robot robot, Map map)
        {
            for (int steps = 0; steps < map.Width * map.Height; steps++)
            {
                int newX = random.Next(0, map.Width);
                int newY = random.Next(0, map.Height);
                if (!map.IsObstacle(newX, newY))
                    robot.MoveTo(newX, newY, map);
            }
        }
    }

    public class Map
    {
        private char[,] grid;
        private int width;
        private int height;

        public Map(int width, int height)
        {
            this.width = width;
            this.height = height;
            grid = new char[height, width];

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    grid[y, x] = '.';
        }

        public int Width => width;
        public int Height => height;

        public void AddObstacle(int x, int y)
        {
            if (IsInside(x, y))
                grid[y, x] = '#';
        }

        public void AddDirt(int x, int y)
        {
            if (IsInside(x, y))
                grid[y, x] = 'D';
        }

        public void CleanCell(int x, int y)
        {
            if (IsInside(x, y) && grid[y, x] != '#')
                grid[y, x] = 'C';
        }

        public bool HasDirt(int x, int y) => IsInside(x, y) && grid[y, x] == 'D';
        public bool IsObstacle(int x, int y) => !IsInside(x, y) || grid[y, x] == '#';

        public void Display(int robotX, int robotY)
        {
            Console.Clear();
            Console.WriteLine("Vacuum cleaner robot simulation");
            Console.WriteLine("Legends: #=Obstacles, D=Dirt, .=Empty, R=Robot, C=Cleaned");

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == robotX && y == robotY)
                        Console.Write("R");
                    else
                        Console.Write(grid[y, x]);
                }
                Console.WriteLine();
            }
        }

        private bool IsInside(int x, int y) => x >= 0 && x < width && y >= 0 && y < height;
    }

    public class Robot
    {
        private int x;
        private int y;
        private ICleaningStrategy strategy;

        public Robot(Map map)
        {
            x = 0;
            y = 0;
            strategy = null;
        }

        public void SetStrategy(ICleaningStrategy strategy)
        {
            this.strategy = strategy;
        }

        public void StartCleaning(Map map)
        {
            if (strategy == null)
                throw new InvalidOperationException("No strategy set for Robot.");
            strategy.Clean(this, map);
        }

        public void MoveTo(int newX, int newY, Map map)
        {
            x = newX;
            y = newY;

            if (map.HasDirt(x, y))
                map.CleanCell(x, y);

            map.Display(x, y);
            System.Threading.Thread.Sleep(100);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Initialize robot");

            Map map = new Map(20, 10);

            map.AddDirt(5, 3);
            map.AddDirt(10, 8);

            map.AddObstacle(2, 5);
            map.AddObstacle(12, 3);

            Robot robot = new Robot(map);

            robot.SetStrategy(new S_PatternStrategy());
            robot.StartCleaning(map);

            Console.WriteLine("Switching to random cleaning...");
            Console.ReadKey();

            robot.SetStrategy(new RandomPathStrategy());
            robot.StartCleaning(map);

            Console.WriteLine("Done.");
        }
    }
}
