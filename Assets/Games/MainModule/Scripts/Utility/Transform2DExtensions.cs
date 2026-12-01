using UnityEngine;

namespace Games.MainModule.Scripts.Utility
{
    internal static class Transform2DExtensions
    {
        internal static Vector2 Position2D(this Component component)
        {
            return component.transform.position;
        }

        internal static T Position2D<T>(this T component, Vector2 position) where T : Component
        {
            component.transform.position = position;
            return component;
        }

        internal static Vector2 DirectionTo(this Component component, Component target)
        {
            return target.Position2D() - component.Position2D();
        }

        internal static float ToAngle(this Vector2 direction)
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }

        internal static Vector2 AngleToDirection2D(this float angle)
        {
            var radians = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }
    }
}
