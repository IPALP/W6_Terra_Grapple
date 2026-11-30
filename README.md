<h1 align="center">GRAPPLE</h1>

<p align="center">
  <em>An early version of a first-person grappling-hook game, made in Unity </em>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6.2-black?logo=unity" alt="Unity 6.2">
  <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Blender-E87D0D?logo=blender&logoColor=white" alt="Blender">
  <img src="https://img.shields.io/badge/status-early%20version-yellow" alt="Status: early version">
  <img src="https://img.shields.io/badge/Hack%20Club-Terra%20W6-ec3750" alt="Hack Club Terra week 6">
</p>

<img width="49%" alt="Grappling toward a target" src="https://github.com/user-attachments/assets/8a05c6c4-b3bd-4957-acf1-652b8302bba8" />
  <img width="49%" alt="Stone gate modelled in Blender" src="https://github.com/user-attachments/assets/f5356ab7-cb9e-4363-b1b0-5d3feedbdb8d" />


---

## What is it?

**GRAPPLE** is a first-person game built around one idea: a grappling hook that feels good to use.
Aim at a target, hold the button, and pull yourself through the air on a rope.

This is an **early version**. The core grapple mechanic and the basics around it are in place,
and the level is still a work in progress. I made it for week 6 of Hack Club Terra.

### What's in this version

- [x] First-person movement with run and jump
- [x] **Grappling hook** that pulls you toward the point you aim at, with a visible rope
- [x] Respawn when you fall off the map
- [x] Run timer with a saved **best time**
- [x] UI and crosshair
- [x] A few low-poly assets modelled in Blender
- [ ] A finished level (in progress)

## How to run it

### Play online

https://ipalp.itch.io/w6-grappling-game

### Controls

| Key | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| `Shift` | Run |
| `Space` | Jump |
| `Mouse` | Look around |
| Hold `Left Mouse Button` | Grapple toward the target you aim at |
| `R` | Restart after finishing |

### Run it from source

1. Install **Unity 6.2 (6000.2.13f1)** with the **WebGL** build module if you want to build for the web.
2. Clone this repo: `git clone [your repo URL]`
3. Open Unity Hub, click **Add → Add project from disk**, and select the cloned folder.
4. Open the scene `Assets/Scenes/SampleScene` and press **Play**.
5. To make a web build, use **File → Build Profiles → Web**, then **Build**.

## How I built it

- **Engine and tools:** Unity 6.2 (URP, new Input System), C#, and Blender for the 3D assets.
- **Movement:** a `Rigidbody` player controller with a mouse-look camera, run, jump and a ground check.
- **Grapple:** a raycast from the camera center, limited to the `Grappleable` layer, finds the anchor point. A `LineRenderer` draws the rope from the gun tip, and a force pulls the player toward the anchor while the button is held.
- **Game loop:** a respawn when you fall, a timer that stops at the goal, and a best time saved with `PlayerPrefs`.
- **Art:** a few low-poly assets modelled and exported from Blender.

<details>
<summary><b>How the grapple works, step by step</b></summary>

1. On click, a raycast is fired from the center of the camera and only checks objects on the `Grappleable` layer.
2. If it hits, the hit point is saved as the anchor and a rope is drawn from the gun tip to it.
3. While you hold the button, a force pulls the player toward the anchor, with a maximum pull speed.
4. Normal movement is paused while grappling, so the pull isn't cancelled by the walking code.
5. Releasing the button removes the rope and returns control to the player.

</details>

<details>
<summary><b>Main scripts</b></summary>

| Script | What it does |
| --- | --- |
| `PlayerMovement` | Walking, running, jumping and the ground check |
| `PlayerLook` | Mouse look |
| `GrappleGun` | Raycast, rope and the pull toward the anchor |
| `PlayerRespawn` | Puts the player back at the start after a fall |
| `GameTimer` | Run timer, best time and the win screen |
| `GoalZone` | Detects the player reaching the goal |

</details>

## Roadmap

- [ ] Build out the level
- [ ] Sound and effects
- [ ] More polish on the assets and lighting
