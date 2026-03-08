using System.Collections.Generic;
using Ecosystem.Agents.Actions;
using Ecosystem.Core;

namespace Ecosystem.Agents
{
    public class BehaviorController
    {
        private readonly List<IAction> _actions;
        private IAction _current;

        // Only switch action if new score beats current by this margin (prevents jitter).
        private const float Hysteresis = 0.08f;

        public string CurrentActionName => _current?.Name ?? "None";

        public BehaviorController(List<IAction> actions) => _actions = actions;

        public void Tick(Agent agent, float deltaTime, SimulationContext context)
        {
            IAction best      = null;
            float   bestScore = -1f;

            foreach (var action in _actions)
            {
                float s = action.Score(agent, context);
                if (s > bestScore) { bestScore = s; best = action; }
            }

            if (best != null && best != _current)
            {
                float currentScore = _current?.Score(agent, context) ?? -1f;
                if (bestScore > currentScore + Hysteresis)
                    _current = best;
            }

            _current?.Execute(agent, deltaTime, context);
        }
    }
}
