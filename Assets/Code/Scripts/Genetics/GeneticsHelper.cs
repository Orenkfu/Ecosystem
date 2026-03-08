using UnityEngine;

namespace Ecosystem.Genetics
{
    public static class GeneticsHelper
    {
        public static DNA Crossover(DNA a, DNA b) => new DNA
        {
            speed           = Blend(a.speed,           b.speed),
            perceptionRange = Blend(a.perceptionRange, b.perceptionRange),
            fovAngle        = Blend(a.fovAngle,        b.fovAngle),
            metabolism      = Blend(a.metabolism,      b.metabolism),
            fertility       = Blend(a.fertility,       b.fertility),
            gestationTime   = Blend(a.gestationTime,   b.gestationTime),
            lifespan        = Blend(a.lifespan,        b.lifespan),
            size            = Blend(a.size,            b.size),
            mutationRate    = Blend(a.mutationRate,    b.mutationRate),
        };

        public static DNA Mutate(DNA dna) => new DNA
        {
            speed           = MutateVal(dna.speed,           dna.mutationRate),
            perceptionRange = MutateVal(dna.perceptionRange, dna.mutationRate),
            fovAngle        = MutateVal(dna.fovAngle,        dna.mutationRate),
            metabolism      = MutateVal(dna.metabolism,      dna.mutationRate),
            fertility       = MutateVal(dna.fertility,       dna.mutationRate),
            gestationTime   = MutateVal(dna.gestationTime,   dna.mutationRate),
            lifespan        = MutateVal(dna.lifespan,        dna.mutationRate),
            size            = MutateVal(dna.size,            dna.mutationRate),
            mutationRate    = MutateVal(dna.mutationRate,    dna.mutationRate),
        };

        private static float Blend(float a, float b) => Mathf.Lerp(a, b, Random.value);

        private static float MutateVal(float value, float rate) =>
            Mathf.Max(0.001f, value * (1f + Random.Range(-rate, rate)));
    }
}
