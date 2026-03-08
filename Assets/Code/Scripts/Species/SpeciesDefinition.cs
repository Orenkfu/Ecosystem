using UnityEngine;
using Ecosystem.Genetics;

namespace Ecosystem.Species
{
    [CreateAssetMenu(fileName = "NewSpecies", menuName = "Ecosystem/Species Definition")]
    public class SpeciesDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string    speciesName;
        public AgentType agentType;
        public Diet      diet;
        public int       litterSize = 1;

        [Header("Base DNA")]
        public float baseSpeed           = 3f;
        public float basePerceptionRange = 10f;
        public float baseFovAngle        = 180f;
        public float baseMetabolism      = 1f;
        public float baseFertility       = 1f;
        public float baseGestationTime   = 15f;
        public float baseLifespan        = 180f;
        public float baseSize            = 1f;
        public float baseMutationRate    = 0.05f;

        [Header("Initial Population Variance"), Range(0f, 0.5f)]
        public float initialVariance = 0.2f;

        [Header("Need Rates (per second)")]
        public float hungerRate          = 0.008f;
        public float thirstRate          = 0.012f;
        public float fatigueRate         = 0.004f;
        public float reproductionUrgeRate = 0.006f;

        public DNA CreateRandomDNA() => new DNA
        {
            speed           = Vary(baseSpeed),
            perceptionRange = Vary(basePerceptionRange),
            fovAngle        = Vary(baseFovAngle),
            metabolism      = Vary(baseMetabolism),
            fertility       = Vary(baseFertility),
            gestationTime   = Vary(baseGestationTime),
            lifespan        = Vary(baseLifespan),
            size            = Vary(baseSize),
            mutationRate    = Vary(baseMutationRate),
        };

        private float Vary(float v) => v * (1f + Random.Range(-initialVariance, initialVariance));
    }
}
