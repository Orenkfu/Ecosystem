using Ecosystem.Core;

namespace Ecosystem.Agents.Actions
{
    public class SleepAction : IAction
    {
        public string Name => "Sleep";

        private const float RestRate = 0.25f;

        public float Score(Agent agent, SimulationContext context) =>
            agent.Needs.Fatigue * 0.7f;

        public void Execute(Agent agent, float deltaTime, SimulationContext context)
        {
            // Stand still and recover fatigue
            agent.Needs.Rest(RestRate * deltaTime);
        }
    }
}
