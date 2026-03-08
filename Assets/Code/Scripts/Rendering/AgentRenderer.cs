using UnityEngine;
using Ecosystem.Agents;

namespace Ecosystem.Rendering
{
    /// <summary>Syncs a GameObject's transform to a simulation Agent each frame.</summary>
    public class AgentRenderer : MonoBehaviour
    {
        private Agent _agent;

        /// <summary>
        /// When true this agent's debug label is shown even when the global overlay is off.
        /// Toggle by clicking the agent in the scene.
        /// </summary>
        public bool ShowDebug { get; private set; }

        public void Initialize(Agent agent, Color color)
        {
            _agent = agent;
            float s = agent.DNA.size;
            transform.localScale = new Vector3(s, s * 1.5f, s);
            GetComponent<Renderer>().material.color = color;
        }

        private void Update()
        {
            if (_agent == null || !_agent.IsAlive) { Destroy(gameObject); return; }
            transform.position = _agent.Position;
            if (_agent.FacingDirection.sqrMagnitude > 0.001f)
                transform.forward = _agent.FacingDirection;
        }

        private void OnMouseDown() => ShowDebug = !ShowDebug;
    }
}
