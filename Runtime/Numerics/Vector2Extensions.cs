using UnityEngine;

namespace Bonk.StandardLibrary.Numerics
{
    public static class Vector2Extensions
    {
        public static Vector3 ToVector3(this Vector2 vector2, float z = 0) {
            var vector3 = (Vector3)vector2;
            vector3.z = z;
            return vector3;
        }

        public static Vector2 Rotate(this Vector2 v, float degrees) {
            var sin = Mathf.Sin(degrees * Mathf.Deg2Rad);
            var cos = Mathf.Cos(degrees * Mathf.Deg2Rad);
         
            var tx = v.x;
            var ty = v.y;
            v.x = (cos * tx) - (sin * ty);
            v.y = (sin * tx) + (cos * ty);
            
            return v;
        }
    }
}
