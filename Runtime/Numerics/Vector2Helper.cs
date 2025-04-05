using UnityEngine;

namespace Bonk.StandardLibrary.Numerics
{
    public static class Vector2Helper
    {
        public static Vector2 GetRandomInArea(Vector2 a, Vector2 b)
        {
            var (min, max) = GetMinMaxVectors(a, b);
            return new Vector2(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y)
            );
        }

        private static (Vector2 min, Vector2 max) GetMinMaxVectors(Vector2 a, Vector2 b)
        {
            var min = new Vector2(
                Mathf.Min(a.x, b.x),
                Mathf.Min(a.y, b.y)
            );

            var max = new Vector2(
                Mathf.Max(a.x, b.x),
                Mathf.Max(a.y, b.y)
            );

            return (min, max);
        }
    }   
}