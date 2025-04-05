namespace Bonk.StandardLibrary.Numerics
{
    public static class NumberExtensions
    {
        public static bool IsInRange(this float f, float min, float max) =>
            f >= min && f <= max;
    }
   
}