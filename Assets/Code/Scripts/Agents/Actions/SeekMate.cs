using System.Linq;
using UnityEngine;
using Ecosystem.Core;

namespace Ecosystem.Agents.Actions
{
    /// <summary>
    /// Males only — finds a receptive female of the same species and mates.
    /// Females score 0 so this action is effectively disabled for them;
    /// they are found passively by males.
    /// </summary>
    public class SeekMate : IAction
    {
        public string Name => "SeekMate";

        private Agent _target;
        private const float MateRange = 1.5f;

        public float Score(Agent agent, SimulationContext context)
        {
            if (agent.Sex != Sex.Male || !agent.CanReproduce()) return 0f;
            return agent.Needs.ReproductionUrge * 0.6f;
        }

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            if (_target == null || !_target.IsAlive || !_target.CanReproduce())
                _target = FindMate(agent, context);
            if (_target == null) return;

            if (Vector3.Distance(agent.Position, _target.Position) <= MateRange)
            {
                agent.MateWith(_target);
                _target = null;
            }
            else
            {
                agent.Move(_target.Position - agent.Position, deltaTime);
            }
        }

        private Agent FindMate(Agent agent, SimulationContext context)
        {
            var nearby = context.GetNearbyAgents(agent.Position, agent.DNA.perceptionRange);
            return nearby
                .Where(a => a != agent && a.IsAlive
                         && a.Sex == Sex.Female
                         && a.Species == agent.Species
                         && a.CanReproduce()
                         && agent.CanSee(a.Position))
                .OrderBy(a => Vector3.Distance(agent.Position, a.Position))
                .FirstOrDefault();
        }
    }
}
