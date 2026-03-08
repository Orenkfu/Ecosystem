using UnityEngine;

namespace Ecosystem.World
{
    public class GrassPatch
    {
        public Vector3 Position  { get; }
        public float   Amount    { get; private set; }
        public float   MaxAmount { get; }
        public float   RegrowRate { get; }
        public bool    IsAvailable => Amount > 0.05f;

        public GrassPatch(Vector3 position, float maxAmount = 1f, float regrowRate = 0.05f)
        {
            Position  = position;
            MaxAmount = maxAmount;
            Amount    = maxAmount;
            RegrowRate = regrowRate;
        }

        public void Tick(float deltaTime) =>
            Amount = Mathf.Min(Amount + RegrowRate * deltaTime, MaxAmount);

        /// <summary>Removes up to <paramref name="requested"/> food and returns how much was taken.</summary>
        public float Consume(float requested)
        {
            float taken = Mathf.Min(requested, Amount);
            Amount -= taken;
            return taken;
        }
    }
}
