using System.Linq;
using UnityEngine;
using Ecosystem.Core;
using Ecosystem.Data;
using Ecosystem.Species;

namespace Ecosystem.Agents.Actions
{
    /// <summary>Carnivore food action — chases and kills the nearest visible prey.</summary>
    public class Hunt : IAction
    {
        public string Name => "Hunt";

        private Agent _prey;
        private const float KillRange      = 1.5f;
        private const float FoodOnKill     = 0.7f;

        public float Score(Agent agent, SimulationContext context) =>
            agent.Needs.Hunger * 0.9f;

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            if (_prey == null || !_prey.IsAlive)
                _prey = FindPrey(agent, context);

            if (_prey == null) { _wander.Execute(agent, deltaTime, context); return; }

            float dist = Vector3.Distance(agent.Position, _prey.Position);
            if (dist <= KillRange)
            {
                _prey.Die(DeathCause.Predation);
                agent.Needs.Eat(FoodOnKill);
                _prey = null;
            }
            else
            {
                agent.Move(_prey.Position - agent.Position, deltaTime);
            }
        }

        private Agent FindPrey(Agent predator, SimulationContext context)
        {
            var nearby = context.GetNearbyAgents(predator.Position, predator.DNA.perceptionRange);
            return nearby
                .Where(a => a != predator && a.IsAlive
                         && a.Species.diet == Diet.Herbivore
                         && predator.CanSee(a.Position))
                .OrderBy(a => Vector3.Distance(predator.Position, a.Position))
                .FirstOrDefault();
        }

        private readonly Wander _wander = new Wander();
    }
}
