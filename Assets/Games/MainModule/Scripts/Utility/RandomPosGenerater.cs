

using System.Collections.Generic;
using UnityEngine; 

public static class RandomPosGenerater
{
    public static List<Vector2> GetRandomPositionsInCircle(int radius, Vector2 center, int count)
    {
        Vector2[] allArea = { new(radius, radius), new(radius, -radius), new(-radius, radius), new(-radius, -radius) };
        var allPos = new List<Vector2>();
        for(var i=0;i<count;i++)
        {
            var pos = Random.insideUnitCircle;

            var x = Mathf.Abs(pos.x);
            var y = Mathf.Abs(pos.y);

            var index = i % allArea.Length;//计算allArea的下标
            var point = new Vector2(x, y) * allArea[index] + center;
            allPos.Add(point);
        }
        return allPos;
    }
}