using System;

namespace Ecosystem.Genetics
{
    [Serializable]
    public struct DNA
    {
        public float speed;            // movement speed
        public float perceptionRange;  // detection radius
        public float fovAngle;         // field-of-view cone in degrees
        public float metabolism;       // scales hunger/thirst rates
        public float fertility;        // multiplier on reproduction cooldown (lower = faster)
        public float gestationTime;    // seconds from conception to birth
        public float lifespan;         // seconds until old age death
        public float size;             // affects energy cost and combat
        public float mutationRate;     // how far offspring traits drift (0–1)
    }
}
