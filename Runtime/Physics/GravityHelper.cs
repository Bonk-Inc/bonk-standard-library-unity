using Bonk.StandardLibrary.Numerics;
using UnityEngine;

namespace Bonk.StandardLibrary.Physics
{
    public static class GravityHelper
    {
        public static void RotateGravity(float degrees) =>
            Physics2D.gravity = Physics2D.gravity.Rotate(degrees);

        public static void RotateGravityToLeft()
        {
            RotateGravity(-90);
        }

        public static void RotateGravityToRight()
        {
            RotateGravity(90);
        }

        public static void FlipGravity()
        {
            RotateGravity(180);
        }

    }
}
