using UnityEngine;
using Ecosystem.Core;
using Ecosystem.World;

namespace Ecosystem.Agents.Actions
{
    /// <summary>Herbivore food action — walks to nearest grass patch and eats.</summary>
    public class SeekFood : IAction
    {
        public string Name => "SeekFood";

        private GrassPatch  _target;
        private const float EatRange           = 1.5f;
        private const float EatRate            = 0.5f;
        private const float SatisfiedThreshold = 0.05f;

        public float Score(Agent agent, SimulationContext context) =>
            agent.Needs.Hunger * 0.9f;

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            if (_target == null || !_target.IsAvailable)
                _target = context.FindNearestGrass(agent.Position);
            if (_target == null) { _wander.Execute(agent, deltaTime, context); return; }

            if (Vector3.Distance(agent.Position, _target.Position) <= EatRange)
            {
                float eaten = _target.Consume(EatRate * deltaTime);
                agent.Needs.Eat(eaten);
                if (!_target.IsAvailable || agent.Needs.Hunger <= SatisfiedThreshold)
                    _target = null;
            }
            else
            {
                agent.Move(_target.Position - agent.Position, deltaTime);
            }
        }

        private readonly Wander _wander = new Wander();
    }
}
