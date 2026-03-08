using System.Linq;
using UnityEngine;
using Ecosystem.Core;
using Ecosystem.Species;

namespace Ecosystem.Agents.Actions
{
    /// <summary>
    /// Prey escape action.
    ///
    /// Scoring uses a raised floor so that ANY visible predator triggers a meaningful
    /// flee urgency — a distant fox scores 0.65 (interrupts sleep/mating), a nearby
    /// fox scores up to 1.0 (overrides everything). This prevents the previous bug
    /// where a hungry rabbit wouldn't flee until the fox was practically touching it.
    /// </summary>
    public class Flee : IAction
    {
        public string Name => "Flee";

        private Vector3 _fleeDir;
        private float   _scanTimer;
        private const float ScanInterval = 0.25f;

        public float Score(Agent agent, SimulationContext context)
        {
            var threat = FindNearestThreat(agent, context);
            if (threat == null) return 0f;

            float normalizedDist = Vector3.Distance(agent.Position, threat.Position)
                                   / agent.DNA.perceptionRange;
            float urgency = 1f - Mathf.Clamp01(normalizedDist);

            // Floor of 0.65 means any visible predator beats sleep (0.70×fatigue) and
            // mating (0.60×urge). Rises to 1.0 at close range to beat everything.
            return Mathf.Lerp(0.65f, 1.0f, urgency);
        }

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            _scanTimer -= deltaTime;
            if (_scanTimer <= 0f)
            {
                _scanTimer = ScanInterval;
                var threat = FindNearestThreat(agent, context);
                _fleeDir = threat != null
                    ? (agent.Position - threat.Position).normalized
                    : Vector3.zero;
            }

            if (_fleeDir != Vector3.zero)
                agent.Move(_fleeDir, deltaTime);
        }

        private Agent FindNearestThreat(Agent prey, SimulationContext context)
        {
            var nearby = context.GetNearbyAgents(prey.Position, prey.DNA.perceptionRange);
            return nearby
                .Where(a => a != prey && a.IsAlive
                         && a.Species.diet == Diet.Carnivore
                         && prey.CanSee(a.Position))
                .OrderBy(a => Vector3.Distance(prey.Position, a.Position))
                .FirstOrDefault();
        }
    }
}
