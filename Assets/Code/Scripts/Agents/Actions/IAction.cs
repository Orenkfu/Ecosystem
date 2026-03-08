using Ecosystem.Core;

namespace Ecosystem.Agents.Actions
{
    public interface IAction
    {
        string Name { get; }

        /// <summary>Returns 0–1 urgency. Higher wins.</summary>
        float Score(Agent agent, SimulationContext context);

        void Execute(Agent agent, float deltaTime, SimulationContext context);
    }
}
