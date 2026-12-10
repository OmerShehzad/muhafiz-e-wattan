
# Muhafiz e Wattan

### 3D Single-Player, Multiplayer and Virtual Reality Gaming System

![Unity](https://img.shields.io/badge/Unity-2017-black)
![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![Photon](https://img.shields.io/badge/Networking-Photon-blue)
![VR](https://img.shields.io/badge/VR-Oculus%20Rift-orange)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6)
![Project](https://img.shields.io/badge/Project-Final%20Year-success)

![Muhafiz e Wattan](screenshots/interfaces/cover.webp)

## Project Overview

Muhafiz e Wattan is a Unity-based 3D first-person gaming system developed as a collaborative Final Year Project (FYP) for the BS Software Engineering programme at COMSATS University Islamabad, Wah Campus.

The project combines interactive 3D environments, single-player gameplay, multiplayer networking, AI-controlled characters, event-driven programming and virtual reality integration.

This repository presents a retrospective technical showcase of the academic project, including selected recovered C# source code, software architecture, academic documentation, original visual materials and gameplay demonstrations.

## Project Profile

| Attribute | Details |
|---|---|
| Portfolio Author | Umar Shehzad |
| Academic Programme | BS Software Engineering |
| Institution | COMSATS University Islamabad, Wah Campus |
| Project Type | Final Year Project — Collaborative Academic Development |
| Game Engine | Unity 3D |
| Programming Language | C# |
| Networking Framework | Photon Unity Networking (PUN) |
| VR Hardware | Oculus Rift |
| Target Platform | Windows PC |
| Portfolio Restoration | December 2026 |

## Quick Navigation

- [Source Code](#source-code)
- [Single-Player Mode](#single-player-mode)
- [Multiplayer Mode](#multiplayer-mode)
- [Virtual Reality Integration](#virtual-reality-integration)
- [System Architecture](#system-architecture)
- [Academic Documentation](#academic-documentation)
- [Gameplay Gallery and Trailer](#gameplay-gallery-and-trailer)
- [Project Recovery and Validation](#project-recovery-and-validation)

## Key Features

### Single-Player Mode

- Interactive first-person 3D environments.
- Five recovered level scenes in the Rush variant.
- AI-controlled non-player characters.
- Health, ammunition and gameplay HUD management.
- Target-based mission objectives.
- Collision-based scoring mechanisms.
- Level selection and progression logic.
- Pause, restart and game-over interfaces.
- Event-driven gameplay management.

![Recovered Gameplay](screenshots/singleplayer/rush-level-03-city.webp)

[View Single-Player Technical Documentation](docs/technical/Single-Player.md)

### Multiplayer Mode

The recovered multiplayer implementation uses Photon Unity Networking for room-based multiplayer sessions.

The recovered source code contains implementation logic for:

- Network connection and lobby management.
- Multiplayer room creation and joining.
- Networked player instantiation.
- Local player ownership and camera management.
- Remote Procedure Calls (RPCs).
- Networked gameplay and animation events.
- Player identification and health information.
- AI-controlled network entities.
- Session-level scoring and gameplay statistics.
- In-room communication.

[View Multiplayer Technical Documentation](docs/technical/Multiplayer-Photon.md)

## Multiplayer Interface Concepts

The following AI-assisted illustrations were created during portfolio restoration to communicate possible multiplayer interfaces and interaction workflows.

They are conceptual reconstructions, not screenshots of the original running game.

### Multiplayer Lobby

![Multiplayer Lobby Concept](screenshots/multiplayer/multiplayer-lobby.png)

### Attacking and Defending Team Selection

![Team Selection Concept](screenshots/multiplayer/team-selection.png)

### Multiplayer Network Architecture

![Photon Network Architecture Concept](screenshots/multiplayer/photon-network-architecture.png)

Illustrated room names, player counts, latency values, team rules, server arrangements and additional interface features are illustrative examples rather than measured results or independently verified historical functionality.

## Virtual Reality Integration

The original project incorporated Oculus Rift virtual reality support.

According to the developer's historical account, VR functionality was implemented and tested during the original development period.

The integration was intended to provide:

- Immersive first-person interaction.
- Head-tracking-based camera orientation.
- Stereoscopic rendering.
- Interactive three-dimensional environments.

![Historical VR Material](screenshots/vr/original-vr-connection.webp)

The original VR hardware is no longer available for current validation. The recovered materials do not establish a complete reproducible VR configuration.

[View Virtual Reality Documentation](src/vr/README.md)

## Source Code

This repository includes selected recovered C# scripts from the academic project. The scripts are organised by functional responsibility to facilitate technical review.

### Core Management

| Source File | Responsibility |
|---|---|
| [GameManager.cs](src/core/GameManager.cs) | Menu management, settings and scene navigation |

### Single-Player Implementation

| Source File | Responsibility |
|---|---|
| [GamePlayController.cs](src/singleplayer/GamePlayController.cs) | Gameplay state, HUD and level progression |
| [CountPoints.cs](src/singleplayer/CountPoints.cs) | Collision-based scoring |
| [ScoreManager.cs](src/singleplayer/ScoreManager.cs) | Score management and user interface updates |

### Multiplayer Implementation

| Source File | Responsibility |
|---|---|
| [roomMan.cs](src/multiplayer/roomMan.cs) | Photon connection, lobby and room management |
| [scoreManager.cs](src/multiplayer/scoreManager.cs) | Multiplayer scoring events |
| [aiCon.cs](src/multiplayer/aiCon.cs) | AI behaviour and network interaction |
| [animManager.cs](src/multiplayer/animManager.cs) | Networked animation events |
| [playerName.cs](src/multiplayer/playerName.cs) | Player identification and health |
| [wepScript.cs](src/multiplayer/wepScript.cs) | Gameplay mechanics and network events |
| [wepSwitcher.cs](src/multiplayer/wepSwitcher.cs) | Equipment switching |
| [bulScript.cs](src/multiplayer/bulScript.cs) | Projectile management |

### Legacy Implementation

| Source File | Responsibility |
|---|---|
| [gamemanger3.cs](src/legacy/gamemanger3.cs) | Earlier gameplay management implementation |
| [TIMeR.cs](src/legacy/TIMeR.cs) | Countdown timer prototype |

The legacy scripts are preserved for historical and technical reference and may contain incomplete functionality.

The published source collection is not a standalone buildable Unity project. External dependencies, restricted assets and SDKs are not bundled.

[Browse Source Code](src/)

## System Architecture

The project integrates several software engineering components.

| Component | Responsibility |
|---|---|
| Presentation Layer | Menus, HUD and user interaction |
| Gameplay Management | Game state and level progression |
| Player Controller | Movement and player interaction |
| AI System | NPC behaviour and navigation |
| Networking Layer | Photon rooms, ownership and RPC events |
| Scoring System | Gameplay statistics and feedback |
| VR Integration | Immersive interaction and rendering |
| Environment Layer | 3D scenes, assets and physics |

[View Detailed System Architecture](architecture/System-Architecture.md)

## Academic Documentation

The following documents preserve the original academic requirements, system design and project presentation.

| Document | Description | Access |
|---|---|---|
| Software Requirements Specification | Functional and non-functional requirements, system scope and design | [View PDF](docs/academic/SRS.pdf) |
| Final Year Project Report | Academic project report, implementation and system documentation | [View PDF](docs/academic/Project-Report.pdf) |
| Project Presentation | Original academic presentation and visual overview | [View PDF](docs/academic/Project-Presentation.pdf) |

Historical documents retain their original academic titles and team attribution.

## Gameplay Gallery and Trailer

### Original Project Interfaces

![Original Main Menu](screenshots/interfaces/original-main-menu.webp)

![Original Mode Selection](screenshots/interfaces/original-mode-selection.webp)

### Recovered Single-Player Environments

| Level 1 | Level 2 |
|---|---|
| ![Level 1](screenshots/singleplayer/rush-level-01.webp) | ![Level 2](screenshots/singleplayer/rush-level-02-exterior.webp) |

| Level 3 | Level 4 |
|---|---|
| ![Level 3](screenshots/singleplayer/rush-level-03-street.webp) | ![Level 4](screenshots/singleplayer/rush-level-04-industrial.webp) |

### Level 5

![Level 5](screenshots/singleplayer/rush-level-05-woodland.webp)

### Original Project Trailer

[View or Download Original Game Trailer (MP4)](media/trailer/Muhafiz-Trailer.mp4)

[Explore Complete Screenshot Gallery](screenshots/)

Historical project images and screenshots captured during Unity Editor play mode are distinguished from newly reconstructed multiplayer illustrations.

## Technologies and Engineering Concepts

- Unity 3D
- C#
- Photon Unity Networking
- Oculus Rift
- Object-Oriented Programming
- Event-Driven Programming
- Multiplayer Communication
- Remote Procedure Calls
- Game State Management
- AI Navigation and Behaviour
- User Interface Development
- Software Requirements Engineering
- System Architecture and Modelling
- Legacy Software Recovery

## Repository Organisation

```text
muhafiz-e-wattan/
|
|-- architecture/
|-- docs/
|   |-- academic/
|   |-- technical/
|-- media/
|   |-- trailer/
|-- screenshots/
|   |-- interfaces/
|   |-- multiplayer/
|   |-- singleplayer/
|   |-- vr/
|-- src/
|   |-- core/
|   |-- singleplayer/
|   |-- multiplayer/
|   |-- legacy/
|   |-- vr/
|-- README.md
|-- .gitignore
```

## Project Recovery and Validation

The legacy project was revisited in December 2026 to preserve its software engineering and academic value.

| Component | Recovery Status |
|---|---|
| Unity Project | Reopened in Unity 2017 |
| Single-Player Scenes | Five recovered level scenes entered play mode |
| Gameplay Screenshots | Captured during Unity Editor play mode |
| C# Source Code | 14 selected recovered scripts |
| Multiplayer Implementation | Recovered source code reviewed |
| Live Multiplayer Connectivity | Not currently revalidated |
| VR Functionality | Historically tested according to developer account; not currently revalidated |
| Academic Documentation | Recovered |
| Original Trailer | Recovered |
| Multiplayer Interface Illustrations | Conceptually reconstructed |

The recovered implementation may contain legacy compatibility issues, runtime exceptions and incomplete experimental functionality.

This repository is a technical portfolio showcase rather than a complete standalone Unity distribution.

## Attribution and Third-Party Dependencies

Muhafiz e Wattan was developed as a collaborative final-year academic project at COMSATS University Islamabad, Wah Campus.

This repository is maintained by Umar Shehzad as part of his personal software engineering portfolio.

Original team contributions and third-party intellectual property remain attributed to their respective owners.

Commercial Unity assets, proprietary SDKs, restricted source code, credentials and files without confirmed redistribution permissions are excluded from public distribution.

## Portfolio Author

**Umar Shehzad**

- BS Software Engineering
- MSc Data Science
- Software Engineering, Data Science and AI Research

[Personal Portfolio](https://omershehzad.github.io/) | [GitHub Profile](https://github.com/OmerShehzad)

---

*Preserving an academic software engineering project through source-code recovery, technical documentation and historical preservation.*
