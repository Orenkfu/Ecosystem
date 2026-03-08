using System;
using System.Collections.Generic;
using UnityEngine;
using Ecosystem.Agents;
using Ecosystem.Core;

namespace Ecosystem.Rendering
{
    /// <summary>
    /// Listens to SimulationWorld events and manages GameObjects for all agents.
    /// Uses primitive meshes — replace with proper prefabs when art is ready.
    /// </summary>
    public class WorldRenderer : MonoBehaviour
    {
        [Header("Agent Colors")]
        [SerializeField] private Color rabbitColor = Color.white;
        [SerializeField] private Color foxColor    = new Color(0.9f, 0.45f, 0.1f);

        [Header("Resource Colors")]
        [SerializeField] private Color grassColor = new Color(0.2f, 0.7f, 0.2f);
        [SerializeField] private Color waterColor = new Color(0.1f, 0.4f, 0.9f);

        [Header("Ground")]
        [SerializeField] private Color groundColor = new Color(0.32f, 0.25f, 0.14f);

        private SimulationWorld _world;
        private Transform       _agentRoot;
        private Transform       _resourceRoot;

        private readonly Dictionary<Guid, AgentRenderer> _renderers = new();

        // ── Public API for debug overlay ──────────────────────────────────────

        public bool TryGetRenderer(Guid agentId, out AgentRenderer renderer) =>
            _renderers.TryGetValue(agentId, out renderer);

        // ─────────────────────────────────────────────────────────────────────

        public void Initialize(SimulationWorld world)
        {
            _world        = world;
            _agentRoot    = new GameObject("Agents").transform;
            _resourceRoot = new GameObject("Resources").transform;
            _agentRoot.SetParent(transform);
            _resourceRoot.SetParent(transform);

            _world.OnAgentSpawned += CreateAgentGO;
            _world.OnAgentDied    += (a, _) => RemoveAgentGO(a);

            CreateGround(world.Bounds);

            foreach (var patch in world.Resources.GrassPatches)
            {
                var go = CreatePrimitive(PrimitiveType.Quad, grassColor, _resourceRoot, removeCollider: true);
                go.transform.position   = patch.Position + Vector3.up * 0.02f;
                go.transform.localScale = Vector3.one * 1.5f;
                go.transform.rotation   = Quaternion.Euler(90f, 0f, 0f);
            }

            foreach (var src in world.Resources.WaterSources)
            {
                var go = CreatePrimitive(PrimitiveType.Cylinder, waterColor, _resourceRoot, removeCollider: true);
                go.transform.position   = src.Position;
                go.transform.localScale = new Vector3(src.Radius * 2f, 0.05f, src.Radius * 2f);
            }
        }

        private void CreateGround(WorldBounds bounds)
        {
            // Unity's Plane primitive is 10×10 units — scale to cover the full world
            var go = CreatePrimitive(PrimitiveType.Plane, groundColor, _resourceRoot, removeCollider: true);
            go.name                 = "Ground";
            go.transform.position   = new Vector3(bounds.Width * 0.5f, 0f, bounds.Height * 0.5f);
            go.transform.localScale = new Vector3(bounds.Width / 10f, 1f, bounds.Height / 10f);
        }

        private void CreateAgentGO(Agent agent)
        {
            Color color = agent.Species.agentType switch
            {
                Species.AgentType.Rabbit => rabbitColor,
                Species.AgentType.Fox    => foxColor,
                _                        => Color.magenta,
            };

            // Keep collider so OnMouseDown works for per-agent debug toggle
            var go            = CreatePrimitive(PrimitiveType.Capsule, color, _agentRoot, removeCollider: false);
            var agentRenderer = go.AddComponent<AgentRenderer>();
            agentRenderer.Initialize(agent, color);
            _renderers[agent.Id] = agentRenderer;
        }

        private void RemoveAgentGO(Agent agent)
        {
            if (!_renderers.TryGetValue(agent.Id, out var r)) return;
            _renderers.Remove(agent.Id);
            if (r != null) Destroy(r.gameObject);
        }

        private static GameObject CreatePrimitive(PrimitiveType type, Color color,
                                                   Transform parent, bool removeCollider)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            if (removeCollider)
            {
                var col = go.GetComponent<Collider>();
                if (col) Destroy(col);
            }
            go.GetComponent<Renderer>().material.color = color;
            return go;
        }
    }
}
