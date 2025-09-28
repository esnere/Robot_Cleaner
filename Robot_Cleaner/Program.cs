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
}
