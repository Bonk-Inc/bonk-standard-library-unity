using UnityEngine;

public static class BonkMath
{
    public static float ChangeDomain(float frommin, float frommax, float tomin, float tomax, float value)
    {
        var toT = Mathf.InverseLerp(frommin, frommax, value);
        return Mathf.Lerp(tomin, tomax, toT);
    }
}