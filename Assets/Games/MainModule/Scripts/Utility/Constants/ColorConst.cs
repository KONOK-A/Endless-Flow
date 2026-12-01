using System.Collections.Generic;
using UnityEngine;

namespace Games.MainModule.Scripts.Const
{
    public class ColorConst
    {
        public static Color Locked = new(0.5f, 0.5f, 0.5f, 1f);
        public static Color Visited = new(0.5f, 0.8f, 0.5f, 1f);
        public static Color Attainable = Color.white;



        public static readonly Dictionary<ElementType, Color> ElementColors = new()
        {
            { ElementType.Metal, new Color(1f, 215 / 255f, 0) },
            { ElementType.Wood, Color.green },
            { ElementType.Water, Color.cyan },
            { ElementType.Fire, Color.red },
            { ElementType.Earth, new Color(194f / 255, 142 / 255f, 0) }
        };
    }
}
