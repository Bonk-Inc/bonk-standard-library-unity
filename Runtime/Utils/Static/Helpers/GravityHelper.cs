using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GravityHelper
{
    public static void RotateGravity(float degrees)
    {
        var gravityold = Physics2D.gravity;
        Physics2D.gravity = Physics2D.gravity.Rotate(degrees);
    }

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
