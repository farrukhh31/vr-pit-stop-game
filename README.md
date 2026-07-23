# 🏎️ VR Pit Stop Game

**An Immersive Formula 1 Pit Stop Simulation in Virtual Reality**

![Engine](https://img.shields.io/badge/Engine-Unity%203D-000000)
![Framework](https://img.shields.io/badge/Framework-XR%20Interaction%20Toolkit-orange)
![Platform](https://img.shields.io/badge/Platform-Meta%20Quest%20%7C%20PC%20VR-blue)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![Status](https://img.shields.io/badge/Status-Course%20Project-lightgrey)

Most racing games put you behind the wheel. This one puts you on the other side of the pit wall, where a few seconds decide race outcomes. **VR Pit Stop Game** casts you as a Formula 1 pit crew mechanic: identify the right tire compound, drill out lug nuts with a physical impact gun, swap tires, and re-secure them — all through realistic hand interactions and tactile controller feedback in a fully interactive VR environment.

Built as the final project for **CT-383: Design of AR and VR Applications**, it showcases interface-driven VR architecture, custom shader work, and a polished VFX layer on top of Unity's XR Interaction Toolkit.

## Demo

*Add a gameplay screenshot or GIF here.*

## Table of Contents

- [Features](#features)
- [Gameplay Loop](#gameplay-loop)
- [Tire Compound System](#tire-compound-system)
- [How to Play](#how-to-play)
- [Technical Architecture](#technical-architecture)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Results & Outcomes](#results--outcomes)
- [Challenges & Solutions](#challenges--solutions)
- [Future Work](#future-work)
- [Team](#team)
- [License](#license)

## Features

- 🔧 Realistic tire-change workflow with compound selection (Hard, Medium, Soft)
- 🖐️ Tactile drill feedback via a reusable `IDrillable` interface pattern
- 🎨 Custom stencil-based outline shader for real-time interaction-state feedback
- ⏱️ Timer-driven scoring with a global leaderboard
- 💥 Cartoony VFX system — sparks, smoke, socket flashes, confetti

## Gameplay Loop

| Step | Phase | Description |
|------|-------|-------------|
| 01 | **Car Arrival** | The race car enters the pit bay; the timer starts immediately. |
| 02 | **Compound Selection** | Player identifies the required tire compound (Hard, Medium, or Soft). Wrong pick = time penalty. |
| 03 | **Tire Removal** | Player grabs the impact gun and drills out each wheel's lug nut via the Drillable Interface. |
| 04 | **Tire Swap** | Old tire is removed; the correct-compound tire is socketed onto the hub. |
| 05 | **Secure Tire** | Player re-drills the nut to secure the tire; tactile feedback confirms it's locked in. |
| 06 | **Completion** | All 4 tires changed, timer stops, score submitted, celebration VFX plays. |

## Tire Compound System

| Compound | Color Code | Characteristics |
|----------|------------|------------------|
| Hard | White | Long-lasting, lower grip |
| Medium | Yellow | Balanced performance |
| Soft | Red | Maximum grip, minimum durability |

Installing the wrong compound triggers a red warning outline and a scoring penalty.

## How to Play

1. Wait for the car to enter the pit bay — the timer starts automatically.
2. Check the tire compound required for this stop.
3. Grab the impact gun and drill out each wheel's lug nut.
4. Remove the old tire and grab a replacement of the correct compound.
5. Socket the new tire onto the hub — it only locks in if the compound matches.
6. Re-drill the nut to secure it, feeling the haptics ramp up as it tightens.
7. Repeat for all four wheels, then check your time on the leaderboard.

## Technical Architecture

### VR Interaction Systems

Built on Unity's **XR Interaction Toolkit**, extended with custom logic:

- **Grabbable Objects** — Tires and the impact gun are `XR Grab Interactables`; `Activate`/`Deactivate` events drive the drilling logic.
- **Socket System** — Wheel hubs use `XR Socket Interactors` with compound-specific filtering, so a tire only snaps in if it's the correct type.
- **Interaction Layers** — Custom layers separate hands, tools, and environment colliders to prevent mis-grabs (e.g., grabbing the car body instead of a tire).
- **Tactile Drill Feedback** — Controller haptics scale in frequency and intensity with drilling progress, from a light buzz to a strong rumble at completion.

### The `IDrillable` Interface Pattern

The drilling system's centerpiece is a small interface that decouples the impact gun from whatever it's drilling into:

```csharp
public interface IDrillable
{
    void OnDrillStart();
    void OnDrillComplete();
}
```

Both tires and lug nuts implement `IDrillable` independently. The gun script calls these methods on any detected interactable without knowing what the object actually is — a direct application of the **Dependency Inversion Principle**. New drillable objects (bolts, panels, etc.) can be added later with zero changes to the gun script itself.

### Custom Outline Shader

A stencil-based, post-process outline shader communicates interaction state in real time without Z-fighting:

| Outline | Meaning |
|---------|---------|
| ⚪ White | Grabbable and within reach |
| 🟡 Yellow | Currently selected / hovering |
| 🟢 Green | Correct compound — ready to socket |
| 🔴 Red | Wrong compound, locked, or action not permitted |

### Visual Effects (VFX)

Built with Unity's VFX Graph and Particle System:

- Tire smoke puff on removal
- Spark shower while drilling
- Green flash and star ring on a correct socket lock
- Confetti burst and shockwave on run completion
- Ambient speed lines around the car

## Tech Stack

| Layer | Technology |
|-------|------------|
| Engine | Unity 3D |
| VR Framework | XR Interaction Toolkit |
| Language | C# |
| Shaders | Custom stencil-based outline shader |
| VFX | Unity VFX Graph / Particle System |
| Target Platform | Meta Quest, PC VR |

## Getting Started

### Prerequisites

- Unity Hub + the Unity Editor version this project was built with *(fill in your exact version, e.g. `2022.3 LTS`)*
- XR Interaction Toolkit and XR Plugin Management packages (via the Unity Package Manager)
- An OpenXR or Oculus XR provider configured under **Project Settings → XR Plug-in Management**
- A VR headset — Meta Quest (standalone, Link, or Air Link) or a PC VR headset

### Installation

```bash
git clone https://github.com/<your-username>/vr-pit-stop-game.git
```

1. Open Unity Hub → **Add project** → select the cloned folder.
2. Let Unity resolve packages from `Packages/manifest.json`.
3. Open the main scene from `Assets/Scenes/`.
4. Put on your headset (or enable Link/Air Link) and press **Play**, or build to device via **File → Build Settings**.

## Project Structure

> Suggested layout — adjust to match this repo's actual folders.

```
VR-Pit-Stop-Game/
├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   │   ├── Drillable/       # IDrillable interface + implementations
│   │   ├── Sockets/         # Compound-filtered socket logic
│   │   ├── Interaction/     # Interaction layer configuration
│   │   └── Leaderboard/
│   ├── Shaders/              # Custom stencil outline shader
│   ├── VFX/                  # VFX Graph assets & particle systems
│   ├── Prefabs/
│   └── Materials/
├── Packages/
├── ProjectSettings/
└── README.md
```

## Results & Outcomes

- Complete, playable VR pit stop loop implemented end-to-end
- All 3 tire compounds functional with correct socket filtering
- Leaderboard stores and displays the top 10 completion times
- Custom outline shader operational across 4 distinct interaction states
- Socket system enforces compound correctness with 100% accuracy in testing
- Frame rate held above **72 FPS** on target hardware with all VFX active

## Challenges & Solutions

| Challenge | Problem | Solution |
|-----------|---------|----------|
| Interaction Precision | Players grabbed the wrong objects (car body, environment) | Custom Interaction Layers to mask non-interactive geometry |
| Compound Filtering | Sockets accepted the wrong tire compound | Compound checks inside the Socket Interactor's `CanHover`/`CanSelect` |
| Drill Coupling | Drill logic was hardcoded into tire scripts | Introduced the `IDrillable` interface to decouple fully |
| Haptic Calibration | Feedback felt too subtle or too strong across hardware | Exposed haptic amplitude/duration as serialized, tunable fields |
| Shader Z-Fighting | Outline shader flickered on overlapping meshes | Switched to a stencil-based, two-pass outline render |

## Future Work

- 🤝 Multiplayer mode with a shared leaderboard
- 🔧 Additional tools — jack lifts, fuel hoses, wing adjustments
- 📈 Progressive difficulty — time pressure, random compound calls, mechanical faults
- ✋ Full hand tracking to replace controller input
- 🤖 AI crew members performing parallel pit stop tasks
- 📱 Mobile VR optimization for standalone Quest deployment

---

## Team

Developed for **CT-383 – Design of AR and VR Applications**, Computer Science (Gaming & Animation), NED University of Engineering & Technology, Karachi.

## License

No license has been specified yet. This project was developed for academic purposes — 

---

*Made for CT-383 — Design of AR and VR Applications.*
