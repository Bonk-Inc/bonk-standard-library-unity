using System.Collections.Generic;
using UnityEngine;

namespace Bonk.StandardLibrary.Physics
{
    public static class BoundsCalculationHelper
    {
        public static Bounds CalculateBounds2D(Collider2D[] colliders)
        {
            var bounds = new Bounds[colliders.Length];

            for (int i = 0; i < colliders.Length; i++)
            {
                bounds[i] = colliders[i].bounds;
            }

            return CalculateBounds2D(bounds);
        }

        public static Bounds CalculateBounds2D(Renderer[] renderers)
        {
            var bounds = new Bounds[renderers.Length];

            for (var i = 0; i < renderers.Length; i++)
            {
                bounds[i] = renderers[i].bounds;
            }

            return CalculateBounds2D(bounds);
        }

        public static Bounds CalculateBounds2D(Collider2D[] colliders, Renderer[] renderers)
        {
            var bounds = new List<Bounds>();
            if (colliders.Length > 0)
                bounds.Add(CalculateBounds2D(colliders));
            if (renderers.Length > 0)
                bounds.Add(CalculateBounds2D(renderers));

            var total = CalculateBounds2D(bounds.ToArray());
            return total;
        }

        public static Bounds CalculateBounds2D(Bounds[] allBounds)
        {
            if (allBounds == null || allBounds.Length == 0)
                return new Bounds();

            if (allBounds.Length == 1)
                return allBounds[0];

            var combinedBounds = allBounds[0];
            for (var i = 1; i < allBounds.Length; i++)
            {
                combinedBounds.Encapsulate(allBounds[i]);
            }

            return combinedBounds;
        }
    }
}