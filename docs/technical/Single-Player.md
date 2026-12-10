# Single-Player Architecture — Gameplay Management

## 1. Overview

The single-player component of Muhafiz e Wattan
provides a first-person 3D gameplay experience
using Unity and C#.

The recovered Rush variant contains five playable
level scenes, incorporating interactive environments,
target-based objectives, player health management,
scoring and gameplay progression.

## 2. Technology Stack

- Unity 2017
- C#
- Unity Scene Management
- Unity UI
- Unity Physics
- PlayerPrefs
- Coroutine-based event handling
- Component-based game architecture

## 3. Gameplay Features

- Main menu and gameplay mode selection
- Level selection
- Five recovered gameplay levels
- Player health monitoring
- Heads-up display (HUD)
- Equipment and ammunition display
- Target tracking
- Score management
- Level completion
- Pause and resume
- Restart and level transitions
- Audio volume configuration

## 4. System Architecture

```mermaid
flowchart TD
    A[Main Menu] --> B[Mode Selection]
    B --> C[Single Player]
    C --> D[Level Selection]
    D --> E[Scene Management]
    E --> F[Gameplay Controller]
    F --> G[Player Health and HUD]
    F --> H[Target Tracking]
    F --> I[Score Management]
    F --> J[Pause and Resume]
    H --> K[Completion Check]
    K --> L[Level Completion]
    L --> M[Next Level or Main Menu]
```

## 5. Core Game Management

The GameManager component manages menu navigation,
gameplay mode selection, level selection, audio
configuration and application exit functionality.

Unity PlayerPrefs is used to store the selected
level number and audio volume preferences.

Unity SceneManager is used to load gameplay scenes.

## 6. Gameplay Controller

The GamePlayController component coordinates
the active gameplay state.

Its responsibilities include:

- Monitoring player health.
- Updating gameplay interface elements.
- Displaying equipment and ammunition information.
- Tracking completed targets.
- Evaluating level completion conditions.
- Managing pause and restart operations.
- Loading subsequent gameplay scenes.

The controller uses Unity's Time.timeScale mechanism
to pause and resume gameplay.

## 7. Level Progression

The recovered gameplay controller defines the
following target-completion thresholds:

| Level | Required Targets |
| --- | ---: |
| Level 1 | 12 |
| Level 2 | 4 |
| Level 3 | 4 |
| Level 4 | 4 |
| Level 5 | 7 |

These thresholds are obtained from the recovered
Rush gameplay controller.

The controller evaluates the target counter against
the configured level requirement and initiates
the completion sequence when the condition is met.

All five level scenes were opened during the
December 2026 recovery process. Complete end-to-end
progression was not independently verified.

## 8. Scoring System

The recovered scoring components use Unity
collision and trigger events to update score values.

CountPoints handles collision-based score updates.

ScoreManager maintains a shared score variable
and updates the corresponding gameplay interface.

The recovered scripts contain different scoring
increments for different interaction events.

## 9. Source-Code Components

| File | Responsibility |
| --- | --- |
| GameManager.cs | Menu navigation and scene selection |
| GamePlayController.cs | Gameplay state and level progression |
| CountPoints.cs | Collision-based score updates |
| ScoreManager.cs | Shared scoring and interface updates |
| gamemanger3.cs | Alternative legacy gameplay controller |
| TIMeR.cs | Experimental countdown timer |

The alternative gameplay controller and experimental
timer are retained as historical components rather
than production-ready implementations.

## 10. Component Interaction

```mermaid
flowchart LR
    A[GameManager] --> B[SceneManager]
    B --> C[GamePlayController]
    D[Player State] --> C
    C --> E[Gameplay HUD]
    F[Collision Events] --> G[CountPoints]
    G --> H[ScoreManager]
    H --> E
    C --> I[Level Completion]
```

## 11. Software Engineering Concepts

The recovered implementation illustrates:

- Object-oriented programming
- Component-based architecture
- Event-driven programming
- State management
- Scene lifecycle management
- Collision and trigger handling
- User interface integration
- Local preference persistence
- Modular gameplay responsibilities

## 12. Recovery and Technical Assessment

The recovered single-player project was opened
using Unity 2017.4.38f1 in December 2026.

Gameplay screenshots were captured from the five
recovered level scenes.

Retrospective technical inspection identified
several potential improvements:

- Null-reference protection.
- Consistent level-state updates during transitions.
- Default audio volume initialization.
- Completion of experimental timer functionality.
- Reduction of shared static state.
- Improved separation of interface and gameplay logic.
- Automated gameplay and regression testing.

These are proposed improvements, not completed
modernisation work.

## 13. Repository Scope

This repository is an academic and technical
portfolio showcase.

The single-player source selection originates
from the recovered Rush variant. It represents
part of the historical project recovery rather
than a complete standalone Unity installation.

Third-party dependencies and proprietary assets
are excluded from the intended public distribution.
Publication of recovered scripts is subject to
redistribution permissions.

## 14. Academic Context

Project: Muhafiz e Wattan

Institution: COMSATS University Islamabad, Wah Campus

Portfolio: Umar Shehzad

Project Type: Undergraduate Team Project

Technical Documentation: December 2026
