using System;
using System.Collections.Generic;
using UnityEngine;
using Ecosystem.Agents;
using Ecosystem.Data;
using Ecosystem.Genetics;
using Ecosystem.Species;

namespace Ecosystem.Core
{
    public class SimulationWorld
    {
        public Guid             Id       { get; } = Guid.NewGuid();
        public WorldBounds      Bounds   { get; }
        public ResourceManager  Resources { get; }

        public IReadOnlyList<Agent> Agents => _agents;

        private readonly List<Agent> _agents   = new();
        private readonly List<Agent> _toRemove = new();
        private readonly SpatialGrid _grid;
        private readonly SimulationContext _context;

        // ── Data hooks (wire up later) ─────────────────────────────────────────
        public event Action<Agent>             OnAgentSpawned;
        public event Action<Agent, DeathCause> OnAgentDied;

        // ─────────────────────────────────────────────────────────────────────

        public SimulationWorld(float width, float height)
        {
            Bounds    = new WorldBounds { Width = width, Height = height };
            Resources = new ResourceManager();
            _grid     = new SpatialGrid(10f);
            _context  = new SimulationContext(_grid, Resources, Bounds, this);
        }

        public void Tick(float deltaTime)
        {
            Resources.Tick(deltaTime);

            // Rebuild spatial index
            _grid.Clear();
            foreach (var agent in _agents)
                if (agent.IsAlive) _grid.Insert(agent);

            // Tick all agents
            foreach (var agent in _agents)
                agent.Tick(deltaTime, _context);

            // Remove dead
            foreach (var agent in _agents)
                if (!agent.IsAlive) _toRemove.Add(agent);

            foreach (var dead in _toRemove)
                _agents.Remove(dead);
            _toRemove.Clear();
        }

        // ── Spawning ──────────────────────────────────────────────────────────

        public Agent SpawnAgent(SpeciesDefinition species, DNA dna, Sex sex, Vector3 position)
        {
            Agent agent = species.agentType switch
            {
                AgentType.Rabbit => new Rabbit(species, dna, sex, position),
                AgentType.Fox    => new Fox(species, dna, sex, position),
                _ => throw new ArgumentException($"Unhandled AgentType: {species.agentType}")
            };

            agent.OnDeath += (a, cause) => OnAgentDied?.Invoke(a, cause);
            _agents.Add(agent);
            OnAgentSpawned?.Invoke(agent);
            return agent;
        }

        public Agent SpawnAgent(SpeciesDefinition species, DNA dna, Vector3 position)
        {
            var sex = UnityEngine.Random.value < 0.5f ? Sex.Male : Sex.Female;
            return SpawnAgent(species, dna, sex, position);
        }
    }
}
