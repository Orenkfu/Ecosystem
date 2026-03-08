using System.Collections.Generic;
using UnityEngine;
using Ecosystem.Agents;
using Ecosystem.Genetics;
using Ecosystem.Species;
using Ecosystem.World;

namespace Ecosystem.Core
{
    /// <summary>
    /// Read-only view of the world passed to agents each tick.
    /// Keeps simulation logic decoupled from SimulationWorld internals.
    /// </summary>
    public class SimulationContext
    {
        public WorldBounds Bounds { get; }

        private readonly SpatialGrid     _grid;
        private readonly ResourceManager _resources;
        private readonly SimulationWorld _world;

        public SimulationContext(SpatialGrid grid, ResourceManager resources,
                                 WorldBounds bounds, SimulationWorld world)
        {
            _grid      = grid;
            _resources = resources;
            Bounds     = bounds;
            _world     = world;
        }

        public List<Agent> GetNearbyAgents(Vector3 position, float radius) =>
            _grid.QueryRadius(position, radius);

        public GrassPatch  FindNearestGrass(Vector3 position) =>
            _resources.FindNearestGrass(position);

        public WaterSource FindNearestWater(Vector3 position) =>
            _resources.FindNearestWater(position);

        public Agent SpawnAgent(SpeciesDefinition species, DNA dna, Sex sex, Vector3 position) =>
            _world.SpawnAgent(species, dna, sex, position);
    }
}
