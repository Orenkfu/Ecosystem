using System.Collections.Generic;
using UnityEngine;
using Ecosystem.World;

namespace Ecosystem.Core
{
    public class ResourceManager
    {
        public IReadOnlyList<GrassPatch>  GrassPatches  => _grassPatches;
        public IReadOnlyList<WaterSource> WaterSources  => _waterSources;

        private readonly List<GrassPatch>  _grassPatches = new();
        private readonly List<WaterSource> _waterSources = new();

        public void AddGrassPatch(GrassPatch patch)   => _grassPatches.Add(patch);
        public void AddWaterSource(WaterSource source) => _waterSources.Add(source);

        public void Tick(float deltaTime)
        {
            foreach (var patch in _grassPatches)
                patch.Tick(deltaTime);
        }

        public GrassPatch FindNearestGrass(Vector3 pos)
        {
            GrassPatch best     = null;
            float      bestDist = float.MaxValue;
            foreach (var patch in _grassPatches)
            {
                if (!patch.IsAvailable) continue;
                float d = Vector3.Distance(pos, patch.Position);
                if (d < bestDist) { bestDist = d; best = patch; }
            }
            return best;
        }

        public WaterSource FindNearestWater(Vector3 pos)
        {
            WaterSource best     = null;
            float       bestDist = float.MaxValue;
            foreach (var src in _waterSources)
            {
                float d = Vector3.Distance(pos, src.Position);
                if (d < bestDist) { bestDist = d; best = src; }
            }
            return best;
        }
    }
}
