# Muhafiz e Wattan — System Architecture

## 1. System Overview

Muhafiz e Wattan is an undergraduate software
engineering team project developed using Unity
and C#.

The project incorporates single-player gameplay,
Photon-based multiplayer networking and historical
Oculus Rift virtual reality integration.

This document presents a retrospective architectural
overview based on recovered source code, original
project documentation and historical functionality.

## 2. High-Level System Architecture

```mermaid
flowchart TD
    A[Muhafiz e Wattan] --> B[Main Menu]
    B --> C[Game Mode Selection]

    C --> D[Single-Player Module]
    C --> E[Multiplayer Module]

    D --> G[Level Management]
    D --> H[Gameplay State]
    D --> I[Scoring and HUD]

    E --> J[Photon Networking]
    J --> K[Room Management]
    J --> L[Networked Players]
    J --> M[Distributed Gameplay Events]

    N[Historical Oculus Rift Integration] -.-> O[Camera and Rendering Layer]

    G --> P[Unity Engine]
    H --> P
    I --> P
    K --> P
    L --> P
    M --> P
    O --> P

    P --> Q[Physics and Collision]
    P --> R[3D Environment]
    P --> S[User Interface]
    P --> T[AI Navigation]
```

## 3. Architectural Layers

| Layer | Responsibility |
| --- | --- |
| Presentation | Menus, HUD and player interaction |
| Application | Game state and session management |
| Gameplay | Objectives, scoring and player behaviour |
| Networking | Photon rooms and distributed events |
| Intelligence | AI navigation and character behaviour |
| Virtual Reality | Historical immersive camera and rendering |
| Engine | Unity physics, rendering and scene management |

## 4. Multiplayer Communication Architecture

```mermaid
flowchart TD
    A[Player Client A] <--> C[Photon Networking Service]
    B[Player Client B] <--> C
    D[Additional Clients] <--> C

    C <--> E[Multiplayer Room]

    E --> F[Networked Player Objects]
    E --> G[Networked AI Objects]
    E --> H[Remote Procedure Calls]

    H --> I[Animation Events]
    H --> J[Health and Gameplay Events]
    H --> K[Multiplayer Event Feed]
```

The recovered source establishes the use of Photon
networking APIs. The original server deployment
configuration has not been independently recovered.

## 5. Single-Player Execution Flow

```mermaid
sequenceDiagram
    participant P as Player
    participant M as Game Manager
    participant S as Scene Manager
    participant G as Gameplay Controller
    participant U as Gameplay HUD

    P->>M: Select single-player mode
    P->>M: Select level
    M->>S: Load selected scene
    S->>G: Initialize gameplay
    G->>U: Update player state
    P->>G: Perform gameplay actions
    G->>G: Evaluate objectives
    G->>U: Display completion status
    P->>G: Select next level or restart
```

## 6. Virtual Reality Architecture

```mermaid
flowchart LR
    A[Oculus Rift] --> B[Compatible VR Runtime]
    B --> C[Unity VR Integration]
    C --> D[Head Tracking]
    C --> E[Stereoscopic Rendering]
    D --> F[First-Person Camera]
    E --> G[Immersive Environment]
    F --> G
```

This diagram represents a conceptual reconstruction
of the historical VR integration.

VR functionality was reported as implemented and
tested during the original academic project.
Current headset compatibility has not been revalidated.

## 7. Technologies and Dependencies

| Technology | Application |
| --- | --- |
| Unity 2017 | Game engine and scene management |
| C# | Gameplay and application programming |
| Photon PUN | Multiplayer communication |
| PhotonView and RPC | Distributed gameplay events |
| Oculus Rift | Historical VR experience |
| Unity NavMesh | AI character navigation |
| Rigidbody | Physics-based movement |
| Blender | 3D modelling workflow |
| Visual Studio | Source-code development |
| Git and GitHub | Portfolio preservation |

## 8. Software Engineering Principles

- Object-oriented programming
- Component-based architecture
- Event-driven programming
- Distributed systems communication
- Application state management
- Modular software organisation
- User interface integration
- Physics-based simulation
- Technical documentation
- Retrospective software maintenance

## 9. Supporting Documentation

- [Single-Player Architecture](../docs/technical/Single-Player.md)
- [Photon Multiplayer Architecture](../docs/technical/Multiplayer-Photon.md)
- [Virtual Reality Integration](../src/vr/README.md)

## 10. Recovery and Architectural Limitations

The architectural documentation was prepared
during the December 2026 project recovery.

The recovered source components originate from
multiple historical project variants.

The diagrams describe recovered functionality
and conceptual component relationships. They do
not establish that all components have been
reintegrated into a newly tested executable.

Original third-party assets, proprietary SDKs
and private network configuration are excluded
from the intended public distribution.

## 11. Academic Context

Project: Muhafiz e Wattan

Institution: COMSATS University Islamabad, Wah Campus

Portfolio: Umar Shehzad

Project Type: Undergraduate Team Project

Architecture Documentation: December 2026
