using UnityEngine;

namespace Ecosystem.World
{
    public class WaterSource
    {
        public Vector3 Position { get; }
        public float   Radius   { get; }

        public WaterSource(Vector3 position, float radius = 5f)
        {
            Position = position;
            Radius   = radius;
        }

        public bool IsInRange(Vector3 pos) =>
            Vector3.Distance(pos, Position) <= Radius;
    }
}
