using System;
using UnityEngine;
using Ecosystem.Core;
using Ecosystem.Data;
using Ecosystem.Genetics;
using Ecosystem.Species;

namespace Ecosystem.Agents
{
    public enum Sex      { Male, Female }
    public enum AgeStage { Juvenile, Adult, Elder }

    public abstract class Agent
    {
        // ── Identity ──────────────────────────────────────────────────────────
        public Guid             Id      { get; } = Guid.NewGuid();
        public SpeciesDefinition Species { get; }
        public DNA               DNA     { get; }
        public Sex               Sex     { get; }

        // ── State ─────────────────────────────────────────────────────────────
        public Vector3   Position        { get; set; }
        public Vector3   FacingDirection { get; private set; }
        public NeedsSystem Needs         { get; }
        public float     Age             { get; private set; }
        public AgeStage  AgeStage        { get; private set; } = AgeStage.Juvenile;
        public bool      IsAlive         { get; private set; } = true;
        public DeathCause CauseOfDeath   { get; private set; }

        // ── Reproduction ──────────────────────────────────────────────────────
        public bool  IsPregnant          { get; private set; }
        public float ReproductionCooldown { get; private set; }
        private float _gestationProgress;
        private Agent _father;

        // ── Behavior ──────────────────────────────────────────────────────────
        private readonly BehaviorController _behavior;
        public string CurrentAction => _behavior.CurrentActionName;

        // ── Events ────────────────────────────────────────────────────────────
        public event Action<Agent, DeathCause> OnDeath;
        public event Action<Agent, Agent[]>    OnBirth;  // (mother, offspring[])

        // ─────────────────────────────────────────────────────────────────────

        protected Agent(SpeciesDefinition species, DNA dna, Sex sex,
                        Vector3 position, BehaviorController behavior)
        {
            Species  = species;
            DNA      = dna;
            Sex      = sex;
            Position = position;
            _behavior = behavior;

            // Random initial facing so agents don't all start pointing the same way
            FacingDirection = new Vector3(
                UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f)
            ).normalized;

            Needs = new NeedsSystem(
                species.hungerRate          * dna.metabolism,
                species.thirstRate          * dna.metabolism,
                species.fatigueRate,
                species.reproductionUrgeRate
            );
        }

        // ── Tick ──────────────────────────────────────────────────────────────

        public void Tick(float deltaTime, SimulationContext context)
        {
            if (!IsAlive) return;

            Age += deltaTime;
            UpdateAgeStage();
            if (!IsAlive) return;

            Needs.Tick(deltaTime);
            CheckSurvival();
            if (!IsAlive) return;

            if (ReproductionCooldown > 0f)
                ReproductionCooldown -= deltaTime;

            if (IsPregnant)
                TickGestation(deltaTime, context);

            _behavior.Tick(this, deltaTime, context);

            Position = context.Bounds.Clamp(Position);
        }

        // ── Lifecycle ─────────────────────────────────────────────────────────

        private void UpdateAgeStage()
        {
            if (Age >= DNA.lifespan) { Die(DeathCause.OldAge); return; }
            float r = Age / DNA.lifespan;
            AgeStage = r < 0.15f ? AgeStage.Juvenile
                     : r < 0.80f ? AgeStage.Adult
                                 : AgeStage.Elder;
        }

        private void CheckSurvival()
        {
            if (Needs.Hunger >= 1f)      Die(DeathCause.Starvation);
            else if (Needs.Thirst >= 1f) Die(DeathCause.Dehydration);
        }

        public void Die(DeathCause cause)
        {
            if (!IsAlive) return;
            IsAlive      = false;
            CauseOfDeath = cause;
            OnDeath?.Invoke(this, cause);
        }

        // ── Reproduction ──────────────────────────────────────────────────────

        private void TickGestation(float deltaTime, SimulationContext context)
        {
            _gestationProgress += deltaTime;
            if (_gestationProgress >= DNA.gestationTime)
                GiveBirth(context);
        }

        private void GiveBirth(SimulationContext context)
        {
            IsPregnant         = false;
            _gestationProgress = 0f;
            ReproductionCooldown = DNA.gestationTime; // recovery period

            var offspring = new Agent[Species.litterSize];
            for (int i = 0; i < Species.litterSize; i++)
            {
                var childDNA = GeneticsHelper.Mutate(GeneticsHelper.Crossover(DNA, _father.DNA));
                var childSex = UnityEngine.Random.value < 0.5f ? Sex.Male : Sex.Female;
                offspring[i] = context.SpawnAgent(Species, childDNA, childSex, Position);
            }
            _father = null;
            OnBirth?.Invoke(this, offspring);
        }

        /// <summary>Called by a male agent to initiate pregnancy.</summary>
        public void BeginGestation(Agent father)
        {
            if (IsPregnant || Sex != Sex.Female) return;
            IsPregnant         = true;
            _gestationProgress = 0f;
            _father            = father;
            Needs.Reproduce();
            ReproductionCooldown = DNA.gestationTime * 2f;
        }

        /// <summary>Male initiates mating with a receptive female.</summary>
        public void MateWith(Agent female)
        {
            if (Sex != Sex.Male || !female.CanReproduce()) return;
            female.BeginGestation(this);
            Needs.Reproduce();
            ReproductionCooldown = DNA.gestationTime * 0.3f * DNA.fertility;
        }

        public bool CanReproduce() =>
            IsAlive            &&
            AgeStage == AgeStage.Adult &&
            ReproductionCooldown <= 0f &&
            !IsPregnant        &&
            Needs.ReproductionUrge > 0.5f &&
            Needs.Hunger < 0.8f &&
            Needs.Thirst < 0.8f;

        // ── Movement ──────────────────────────────────────────────────────────

        public void Move(Vector3 direction, float deltaTime)
        {
            if (direction.sqrMagnitude < 0.001f) return;
            FacingDirection = direction.normalized;
            float speed = DNA.speed * AgeSpeedMultiplier();
            Position += FacingDirection * speed * deltaTime;
        }

        private float AgeSpeedMultiplier() => AgeStage switch
        {
            AgeStage.Juvenile => 0.6f,
            AgeStage.Elder    => 0.7f,
            _                 => 1f,
        };

        // ── Perception ────────────────────────────────────────────────────────

        /// <summary>True if <paramref name="target"/> is within FOV cone and range.</summary>
        public bool CanSee(Vector3 target)
        {
            Vector3 toTarget = target - Position;
            if (toTarget.magnitude > DNA.perceptionRange) return false;
            float angle = Vector3.Angle(FacingDirection, toTarget);
            return angle <= DNA.fovAngle * 0.5f;
        }
    }
}
