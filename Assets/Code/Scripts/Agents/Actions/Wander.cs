using UnityEngine;
using Ecosystem.Core;

namespace Ecosystem.Agents.Actions
{
    /// <summary>Default fallback — keeps the agent moving when nothing urgent is needed.</summary>
    public class Wander : IAction
    {
        public string Name => "Wander";

        private Vector3 _target;
        private float   _retargetTimer;

        public float Score(Agent agent, SimulationContext context) => 0.05f;

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            _retargetTimer -= deltaTime;
            if (_retargetTimer <= 0f || Vector3.Distance(agent.Position, _target) < 1f)
            {
                var offset = new Vector3(Random.Range(-15f, 15f), 0f, Random.Range(-15f, 15f));
                _target        = context.Bounds.Clamp(agent.Position + offset);
                _retargetTimer = Random.Range(4f, 9f);
            }
            agent.Move(_target - agent.Position, deltaTime);
        }
    }
}
