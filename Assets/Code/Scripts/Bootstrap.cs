using UnityEngine;
using Ecosystem.Core;
using Ecosystem.Rendering;
using Ecosystem.Species;
using Ecosystem.World;

namespace Ecosystem
{
    /// <summary>
    /// Entry point — creates the SimulationWorld, populates it, and wires up rendering.
    /// Attach to an empty GameObject in the scene.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [Header("World Size")]
        [SerializeField] private float worldWidth  = 150f;
        [SerializeField] private float worldHeight = 150f;

        [Header("Species (assign ScriptableObjects)")]
        [SerializeField] private SpeciesDefinition rabbitSpecies;
        [SerializeField] private SpeciesDefinition foxSpecies;

        [Header("Initial Population")]
        [SerializeField] private int initialRabbits = 40;
        [SerializeField] private int initialFoxes   = 8;

        [Header("Resources")]
        [SerializeField] private int grassPatchCount  = 200;
        [SerializeField] private int waterSourceCount = 6;

        [Header("Components (assign in Inspector)")]
        [SerializeField] private SimulationClock clock;
        [SerializeField] private WorldRenderer   worldRenderer;

        private void Start()
        {
            if (rabbitSpecies == null || foxSpecies == null)
            {
                Debug.LogError("[Bootstrap] Species ScriptableObjects not assigned.");
                return;
            }

            var world = new SimulationWorld(worldWidth, worldHeight);

            // Resources must come before agents
            SpawnResources(world);

            // Renderer must subscribe before agents are spawned
            clock.Initialize(world);
            worldRenderer.Initialize(world);

            SpawnAgents(world);
        }

        private void SpawnResources(SimulationWorld world)
        {
            for (int i = 0; i < grassPatchCount; i++)
                world.Resources.AddGrassPatch(new GrassPatch(world.Bounds.RandomPoint()));

            for (int i = 0; i < waterSourceCount; i++)
                world.Resources.AddWaterSource(new WaterSource(world.Bounds.RandomPoint(), 6f));
        }

        private void SpawnAgents(SimulationWorld world)
        {
            for (int i = 0; i < initialRabbits; i++)
                world.SpawnAgent(rabbitSpecies, rabbitSpecies.CreateRandomDNA(), world.Bounds.RandomPoint());

            for (int i = 0; i < initialFoxes; i++)
                world.SpawnAgent(foxSpecies, foxSpecies.CreateRandomDNA(), world.Bounds.RandomPoint());
        }
    }
}
