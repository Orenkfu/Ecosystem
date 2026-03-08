# Ecosystem — Scene Setup

## 1. Create Species ScriptableObjects

In the Project window, right-click and choose **Create > Ecosystem > Species Definition** twice.

### Rabbit
| Field | Value |
|---|---|
| Species Name | `Rabbit` |
| Agent Type | `Rabbit` |
| Diet | `Herbivore` |
| Litter Size | `3` |
| Base Speed | `4` |
| Base Perception Range | `12` |
| Base FOV Angle | `270` |
| Base Metabolism | `1.2` |
| Base Fertility | `0.8` |
| Base Gestation Time | `12` |
| Base Lifespan | `150` |
| Base Size | `0.5` |
| Base Mutation Rate | `0.05` |
| Initial Variance | `0.2` |
| Hunger Rate | `0.010` |
| Thirst Rate | `0.014` |
| Fatigue Rate | `0.004` |
| Reproduction Urge Rate | `0.007` |

### Fox
| Field | Value |
|---|---|
| Species Name | `Fox` |
| Agent Type | `Fox` |
| Diet | `Carnivore` |
| Litter Size | `2` |
| Base Speed | `5` |
| Base Perception Range | `15` |
| Base FOV Angle | `120` |
| Base Metabolism | `0.9` |
| Base Fertility | `1.2` |
| Base Gestation Time | `20` |
| Base Lifespan | `200` |
| Base Size | `0.9` |
| Base Mutation Rate | `0.05` |
| Initial Variance | `0.2` |
| Hunger Rate | `0.006` |
| Thirst Rate | `0.010` |
| Fatigue Rate | `0.003` |
| Reproduction Urge Rate | `0.005` |

---

## 2. Set Up the Scene GameObject

1. In the **Hierarchy**, create an empty GameObject — name it `Ecosystem`.
2. Add these components to it:
   - `Bootstrap`
   - `SimulationClock`
   - `WorldRenderer`
   - `AgentDebugOverlay`

---

## 3. Configure Bootstrap

| Field | Value |
|---|---|
| World Width | `150` |
| World Height | `150` |
| Rabbit Species | *(assign Rabbit ScriptableObject)* |
| Fox Species | *(assign Fox ScriptableObject)* |
| Initial Rabbits | `40` |
| Initial Foxes | `8` |
| Grass Patch Count | `200` |
| Water Source Count | `6` |
| Clock | *(assign the SimulationClock component)* |
| World Renderer | *(assign the WorldRenderer component)* |

---

## 4. Configure SimulationClock

| Field | Value | Notes |
|---|---|---|
| Time Scale | `1` | Increase to fast-forward |
| Ticks Per Frame | `1` | Increase for faster-than-realtime simulation |

---

## 5. Configure WorldRenderer

The default colors work out of the box. Optionally adjust:

| Field | Default |
|---|---|
| Rabbit Color | White |
| Fox Color | Orange |
| Grass Color | Green |
| Water Color | Blue |
| Ground Color | Earthy brown |

The ground plane is generated automatically at Play time to match the world dimensions.

---

## 6. Configure AgentDebugOverlay

| Field | Value |
|---|---|
| Clock | *(assign the SimulationClock component)* |
| World Renderer | *(assign the WorldRenderer component)* |
| Global Enabled | `true` |

**Controls at runtime:**

| Input | Effect |
|---|---|
| **G** | Toggle all debug labels on/off |
| **Click agent** | Pin/unpin that agent's label (stays visible when global is off) |

Label shows: species, sex, age stage, current action, need percentages, and age.

---

## 7. Camera

1. Add a `CameraController` component to the **Main Camera**.
2. Set a starting position with a good view of the world:
   - Position: `(75, 80, -15)`
   - Rotation: `(40, 0, 0)`

**Controls at runtime:**

| Input | Effect |
|---|---|
| **Right mouse (hold)** | Look around |
| **WASD** | Move horizontally (ground-parallel, ignores pitch) |
| **Q / E** | Move down / up |
| **Mouse scroll** | Dolly forward / back |
| **Left Shift** | Speed boost (×3) |

---

## 8. Hit Play

Agents spawn as colored capsules on the generated terrain:
- **White** = Rabbit
- **Orange** = Fox

Agents move, hunt, eat, drink, sleep, and reproduce autonomously. Foxes die if they can't catch rabbits. Rabbits die from starvation, dehydration, predation, or old age. Offspring inherit blended + mutated DNA from both parents.

---

## Fast-Forward & Multiple Worlds

**Fast-forward**: raise `SimulationClock > Ticks Per Frame` (e.g. `10`) or `Time Scale` (e.g. `5`).

**Multiple worlds**: duplicate the `Ecosystem` GameObject. Each instance runs an independent simulation with its own population and random seed.

---

## Adding a New Species (future)

1. Create a new `SpeciesDefinition` asset and set `Agent Type` to the appropriate enum value.
2. Add a new `AgentType` enum entry in `AgentType.cs`.
3. Create a subclass of `Agent` (e.g. `Deer.cs`) with its action list.
4. Add a case for it in `SimulationWorld.SpawnAgent`.
5. Assign the asset to `Bootstrap`.
