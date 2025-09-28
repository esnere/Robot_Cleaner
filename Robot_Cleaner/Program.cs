using System;

namespace CleanerApplication
{
    public interface ICleaningStrategy
    {
        void Clean(Robot robot, Map map);
    }
}
