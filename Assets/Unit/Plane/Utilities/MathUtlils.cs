using UnityEngine;

public class MathUtlils
{
    public static float InverseLerpSigned(float a, float b,float value)
    {
        return Mathf.InverseLerp(a, b, value) * 2f-1f;
    }
}
