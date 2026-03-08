using System.Collections.Generic;
using UnityEngine;
using Ecosystem.Agents;

namespace Ecosystem.Core
{
    /// <summary>Uniform grid for fast radius queries on agents.</summary>
    public class SpatialGrid
    {
        private readonly float _cellSize;
        private readonly Dictionary<(int, int), List<Agent>> _cells = new();

        public SpatialGrid(float cellSize = 10f) => _cellSize = cellSize;

        public void Clear()
        {
            foreach (var list in _cells.Values)
                list.Clear();
        }

        public void Insert(Agent agent)
        {
            var key = Cell(agent.Position);
            if (!_cells.TryGetValue(key, out var list))
                _cells[key] = list = new List<Agent>();
            list.Add(agent);
        }

        public List<Agent> QueryRadius(Vector3 center, float radius)
        {
            var results    = new List<Agent>();
            int cellRadius = Mathf.CeilToInt(radius / _cellSize);
            var origin     = Cell(center);

            for (int x = -cellRadius; x <= cellRadius; x++)
            for (int z = -cellRadius; z <= cellRadius; z++)
            {
                var key = (origin.Item1 + x, origin.Item2 + z);
                if (!_cells.TryGetValue(key, out var list)) continue;
                foreach (var agent in list)
                    if (agent.IsAlive && Vector3.Distance(agent.Position, center) <= radius)
                        results.Add(agent);
            }
            return results;
        }

        private (int, int) Cell(Vector3 p) =>
            (Mathf.FloorToInt(p.x / _cellSize), Mathf.FloorToInt(p.z / _cellSize));
    }
}
