# VR Chemistry Lab — Source Scripts

C# scripts extracted from a Meta Quest 3 VR Chemistry Laboratory Simulation, built in Unity 2022.3.34f1 using the Oculus/OVR Integration SDK.

> **Note:** This repository contains only the `.cs` scripts for reference and documentation purposes. It is not a runnable Unity project — 3D models, scenes, textures, audio, and video assets are excluded.

## Overview

An interactive VR chemistry lab where students perform hands-on experiments, navigate between lab stations via a radial teleport menu, and complete a quiz with AI-generated personalized feedback.

## Features

- **Radial Menu Navigation** — Joystick-driven runtime-built radial UI for teleporting between lab stations, with head/controller offset correction
- **4 Interactive Experiments**
  - Hydrogen Balloon Explosion
  - Lemon / Lime Invisible Ink
  - KNO₃ Crystallization (with in-VR microscope video playback)
  - Sodium–Water Reaction
- **Shared Interaction Pattern** — pick up (trigger + tag) → hand-object swap → target trigger → payoff (VFX/audio) → timed auto-reset
- **Quiz System** — 10 multiple-choice chemistry questions with audio narration, instant feedback, and score tracking
- **Cloud Integration** — Unity Cloud Save for backup, plus a Django REST API submission for AI-generated performance insights (see companion [dashboard repo](#))

## Tech Stack

- Unity 2022.3.34f1
- Meta Quest 3 / OVR (Oculus Integration SDK)
- C#
- Unity Gaming Services (Authentication, Cloud Save)
- TextMeshPro

## Folder Structure

Mirrors the original `Assets/` structure of the Unity project, containing only script files (`.cs`).

## Related

- Backend & AI dashboard: see the companion `vr_lab_dashboard` repository

## Author

Prajwol Khadka
