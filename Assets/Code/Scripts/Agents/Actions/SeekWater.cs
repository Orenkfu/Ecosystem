using UnityEngine;
using Ecosystem.Core;
using Ecosystem.World;

namespace Ecosystem.Agents.Actions
{
    public class SeekWater : IAction
    {
        public string Name => "SeekWater";

        private WaterSource _target;
        private const float DrinkRate        = 0.4f;
        private const float SatisfiedThreshold = 0.05f;

        public float Score(Agent agent, SimulationContext context) =>
            agent.Needs.Thirst * 0.95f;

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            if (_target == null)
                _target = context.FindNearestWater(agent.Position);
            if (_target == null) return;

            if (_target.IsInRange(agent.Position))
            {
                agent.Needs.Drink(DrinkRate * deltaTime);
                if (agent.Needs.Thirst <= SatisfiedThreshold)
                    _target = null;
            }
            else
            {
                // Target the nearest point on the water edge, not the centre
                Vector3 toCenter = _target.Position - agent.Position;
                Vector3 edgePoint = _target.Position - toCenter.normalized * (_target.Radius * 0.9f);
                agent.Move(edgePoint - agent.Position, deltaTime);
            }
        }
    }
}
