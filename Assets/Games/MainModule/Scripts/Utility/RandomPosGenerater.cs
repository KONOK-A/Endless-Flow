

using System.Collections.Generic;
using UnityEngine; 

public static class RandomPosGenerater
{
    public static List<Vector2> GetRandomPositionsInCircle(int radius, Vector2 center, int count)
    {
        var allPos = new List<Vector2>(count);
        if (count == 0) return allPos;
        var firstAngle = Random.Range(0f, 360f);
        var sector = 360f / count;
        for (var i = 0; i < count; i++)
        {
            var angle = (firstAngle + sector * (i + Random.Range(0.15f, 0.85f))) * Mathf.Deg2Rad;
            var offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (radius * Mathf.Sqrt(Random.value));
            allPos.Add(center + offset);
        }
        return allPos;
    }
}
