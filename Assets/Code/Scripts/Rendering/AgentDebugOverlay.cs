using UnityEngine;
using UnityEngine.InputSystem;
using Ecosystem.Agents;

namespace Ecosystem.Rendering
{
    /// <summary>
    /// Renders a context label above each agent showing their current needs and active action.
    ///
    /// Global toggle  — enable/disable via the <see cref="globalEnabled"/> checkbox or press G at runtime.
    /// Per-agent      — click any agent capsule in the scene to pin/unpin its individual label.
    ///                  Pinned agents remain visible even when the global toggle is off.
    /// </summary>
    public class AgentDebugOverlay : MonoBehaviour
    {
        [SerializeField] private SimulationClock clock;
        [SerializeField] private WorldRenderer   worldRenderer;

        [Header("Display")]
        [SerializeField] public bool  globalEnabled = true;
        [SerializeField] private float labelOffsetY = 2.5f;
        [SerializeField] private int   fontSize      = 11;

        private GUIStyle _boxStyle;
        private GUIStyle _labelStyle;
        private Camera   _cam;
        private bool     _stylesBuilt;

        private void Start() => _cam = Camera.main;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.gKey.wasPressedThisFrame)
                globalEnabled = !globalEnabled;
        }

        private void OnGUI()
        {
            if (clock?.World == null) return;
            EnsureStyles();

            foreach (var agent in clock.World.Agents)
            {
                if (!agent.IsAlive) continue;

                bool perAgentOn = worldRenderer != null
                    && worldRenderer.TryGetRenderer(agent.Id, out var r)
                    && r.ShowDebug;

                if (!globalEnabled && !perAgentOn) continue;

                Vector3 screenPos = _cam.WorldToScreenPoint(agent.Position + Vector3.up * labelOffsetY);
                if (screenPos.z < 0f) continue;

                float sx = screenPos.x;
                float sy = Screen.height - screenPos.y;

                string  text    = BuildLabel(agent, perAgentOn);
                var     content = new GUIContent(text);
                Vector2 size    = _labelStyle.CalcSize(content);

                float boxW = size.x + 10f;
                float boxH = size.y + 6f;
                float bx   = sx - boxW * 0.5f;
                float by   = sy - boxH;

                GUI.Box(new Rect(bx, by, boxW, boxH), GUIContent.none, _boxStyle);
                GUI.Label(new Rect(bx + 5f, by + 3f, size.x, size.y), content, _labelStyle);
            }
        }

        private string BuildLabel(Agent agent, bool pinned)
        {
            var    n      = agent.Needs;
            string sex    = agent.Sex == Sex.Male ? "♂" : "♀";
            string pin    = pinned ? " ●" : "";
            string header = $"{agent.Species.speciesName} {sex} {agent.AgeStage}{pin}";
            string action = $"▶ {agent.CurrentAction}";
            string needs  = $"H {Pct(n.Hunger)}  T {Pct(n.Thirst)}  F {Pct(n.Fatigue)}  ♥ {Pct(n.ReproductionUrge)}";
            string age    = $"Age {agent.Age:F0}s / {agent.DNA.lifespan:F0}s";
            return $"{header}\n{action}\n{needs}\n{age}";
        }

        private static string Pct(float v) => $"{v * 100f:F0}%";

        private void EnsureStyles()
        {
            if (_stylesBuilt) return;
            _stylesBuilt = true;

            var bg     = new Texture2D(2, 2);
            var pixels = new Color[4];
            for (int i = 0; i < 4; i++) pixels[i] = new Color(0f, 0f, 0f, 0.72f);
            bg.SetPixels(pixels);
            bg.Apply();

            _boxStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = bg }
            };

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = fontSize,
                alignment = TextAnchor.UpperLeft,
                normal    = { textColor = Color.white },
                richText  = true,
            };
        }
    }
}
