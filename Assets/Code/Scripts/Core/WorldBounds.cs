using UnityEngine;

namespace Ecosystem.Core
{
    public struct WorldBounds
    {
        public float Width;
        public float Height;

        public Vector3 Clamp(Vector3 p) =>
            new Vector3(Mathf.Clamp(p.x, 0f, Width), p.y, Mathf.Clamp(p.z, 0f, Height));

        public Vector3 RandomPoint() =>
            new Vector3(Random.Range(0f, Width), 0f, Random.Range(0f, Height));
    }
}
