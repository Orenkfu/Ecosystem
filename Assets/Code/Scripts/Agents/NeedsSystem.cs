using System;

namespace Ecosystem.Agents
{
    public class NeedsSystem
    {
        public float Hunger          { get; private set; }
        public float Thirst          { get; private set; }
        public float Fatigue         { get; private set; }
        public float ReproductionUrge { get; private set; }

        private readonly float _hungerRate;
        private readonly float _thirstRate;
        private readonly float _fatigueRate;
        private readonly float _reproductionRate;

        public NeedsSystem(float hungerRate, float thirstRate, float fatigueRate, float reproductionRate)
        {
            _hungerRate       = hungerRate;
            _thirstRate       = thirstRate;
            _fatigueRate      = fatigueRate;
            _reproductionRate = reproductionRate;
        }

        public void Tick(float deltaTime)
        {
            Hunger           = Clamp(Hunger           + _hungerRate       * deltaTime);
            Thirst           = Clamp(Thirst           + _thirstRate       * deltaTime);
            Fatigue          = Clamp(Fatigue          + _fatigueRate      * deltaTime);
            ReproductionUrge = Clamp(ReproductionUrge + _reproductionRate * deltaTime);
        }

        public void Eat(float amount)      => Hunger           = Clamp(Hunger           - amount);
        public void Drink(float amount)    => Thirst           = Clamp(Thirst           - amount);
        public void Rest(float amount)     => Fatigue          = Clamp(Fatigue          - amount);
        public void Reproduce()            => ReproductionUrge = 0f;

        private static float Clamp(float v) => Math.Clamp(v, 0f, 1f);
    }
}
