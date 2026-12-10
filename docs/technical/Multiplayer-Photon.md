# Multiplayer Architecture — Photon Unity Networking

## 1. Overview

The multiplayer component of Muhafiz e Wattan integrates
Photon Unity Networking (PUN) with the Unity game engine
to support networked first-person gameplay, multiplayer
sessions, AI-controlled characters and distributed
gameplay events.

## 2. Technology Stack

- Unity 2017
- C#
- Photon Unity Networking (PUN)
- PhotonView
- Remote Procedure Calls (RPCs)
- Unity NavMesh
- Rigidbody Physics
- Unity UI

## 3. Multiplayer Features

- Network connection and lobby management
- Multiplayer room creation and joining
- Networked player instantiation
- Character selection
- Player identification and health management
- Networked animation events
- AI-controlled opponents
- Multiplayer scoring and event feeds
- Player respawning workflow
- Session disconnection

## 4. System Architecture

```mermaid
flowchart TD
    A[Multiplayer Interface] --> B[Photon Connection]
    B --> C[Multiplayer Lobby]
    C --> D[Create Room]
    C --> E[Join Room]
    D --> F[Multiplayer Session]
    E --> F
    F --> G[Character Selection]
    G --> H[Networked Player Spawning]
    H --> I[Gameplay Controller]
    I --> J[PhotonView and RPC Events]
    J --> K[Remote Clients]
    J --> L[AI Controllers]
    J --> M[Score and Event Management]
```

## 5. Photon Integration

### Connection Management

The room management controller establishes a connection
using the Photon configuration associated with the
Unity project.

    PhotonNetwork.ConnectUsingSettings(verNum);

### Room Management

The networking implementation uses Photon rooms to
create or join multiplayer gameplay sessions.

    PhotonNetwork.JoinOrCreateRoom(
        roomNameField.text, null, null
    );

### Networked Player Instantiation

Player objects are instantiated through Photon using
configured character prefabs and scene spawn points.

The local player controller and first-person camera
are enabled following instantiation.

### Remote Procedure Calls

PhotonView and RPC mechanisms distribute gameplay
events between connected clients.

The recovered implementation includes networked
animation, character health, player identification,
audio events and multiplayer event feeds.

## 6. Source-Code Components

| File | Responsibility |
| --- | --- |
| roomMan.cs | Connection, lobby, rooms and player spawning |
| RigidbodyFPSWalker.cs | Player movement, physics and health |
| aiCon.cs | AI navigation and networked bot behaviour |
| animManager.cs | Networked character animation events |
| playerName.cs | Player identification and health display |
| scoreManager.cs | Multiplayer event feed and bot removal |
| wepScript.cs | Gameplay interactions and network events |
| wepSwitcher.cs | Equipment selection |
| bulScript.cs | Projectile lifecycle management |
| SimpleSmoothMouseLook.cs | Camera orientation and input smoothing |

## 7. Character Selection

The recovered room management implementation contains
references to two character prefabs:

- Assault
- SWAT

The Assault selection method is present in active code,
while an alternative SWAT selection appears in commented
historical code.

An attacking-versus-defending team interface can be
represented as a conceptual reconstruction. Complete
team assignment and team-specific rules have not been
verified in the recovered scripts.

## 8. Artificial Intelligence

The AI subsystem uses Unity NavMeshAgent components
for navigation, destination selection and movement.

Photon networking is used for networked bot creation
and distributed AI gameplay events.

## 9. Software Engineering Concepts

The recovered multiplayer implementation demonstrates:

- Component-based software architecture
- Event-driven programming
- Distributed application communication
- Networked object lifecycle management
- Physics-based character movement
- AI navigation and behaviour
- User interface integration
- Persistent local gameplay statistics

## 10. Technical Limitations

The recovered implementation uses legacy Unity and
Photon APIs.

Static source-code inspection identified opportunities
for improvement, including:

- Defensive null-reference handling
- Division-by-zero protection
- Network event optimisation
- Improved network ownership validation
- Separation of gameplay and networking responsibilities
- Migration to supported Unity and networking APIs

These observations represent retrospective technical
analysis rather than completed modernisation work.

## 11. Recovery and Verification Status

The multiplayer source files were recovered and reviewed
in December 2026.

The presence of Photon API calls establishes historical
networking implementation in the recovered source.

Live multiplayer connectivity, original server deployment,
complete team-based gameplay and compatibility with current
Photon services have not been revalidated.

This repository is a technical and academic portfolio
showcase rather than a complete standalone Unity build.

Third-party SDKs, proprietary assets and private network
configuration are excluded from the intended public package.

## 12. Academic Context

Project: Muhafiz e Wattan

Institution: COMSATS University Islamabad, Wah Campus

Portfolio: Umar Shehzad

Project Type: Undergraduate Team Project

Technical Documentation: December 2026
