using UnityEngine;
using Ecosystem.Core;

namespace Ecosystem.Rendering
{
    /// <summary>
    /// Drives the simulation tick from Unity's Update loop.
    /// Increase <see cref="ticksPerFrame"/> for fast-forward.
    /// Multiple SimulationClock instances can run independent worlds in parallel.
    /// </summary>
    public class SimulationClock : MonoBehaviour
    {
        [SerializeField] private float timeScale    = 1f;
        [SerializeField] private int   ticksPerFrame = 1;

        public SimulationWorld World { get; private set; }

        public void Initialize(SimulationWorld world) => World = world;

        private void Update()
        {
            if (World == null) return;
            float dt = Time.deltaTime * timeScale / ticksPerFrame;
            for (int i = 0; i < ticksPerFrame; i++)
                World.Tick(dt);
        }
    }
}
