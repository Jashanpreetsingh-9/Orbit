# Orbit

A 3D solar system in C#, started from NASA JPL's real planet positions and moved by gravity I wrote myself.

![Orbit demo](docs/demo.gif)

### Full tour

<!-- On github.com, edit this file and drag docs/demo_tour.mp4 onto the line below.
     GitHub will replace it with a user-attachments link that plays inline.
     Then you can delete this comment. -->

[Watch the 28 second tour](docs/demo_tour.mp4): planetary transits across the Sun, Earth crossing in front of it, and Jupiter turning from night to day.

> Work in progress. See [What's next](#whats-next) for where it's heading.

## What it does

- Starts all 8 planets from their **real positions and velocities** on 2026-12-18, pulled from NASA JPL's Horizons system
- Moves them with **Newton's law of gravity**, step by step. Nothing tells a planet to go in a circle; the orbits come out of the physics
- Predicts each orbit and draws it as a ring, using the vis-viva equation to work out the true size of every orbit
- Renders the planets in 3D with real surface maps, a custom lighting shader (day and night sides), Saturn's rings and a starfield
- An orbiting camera you can point at any planet, rotate and zoom

## How it works

### Physics

| Piece      | Choice                                         | Why                                                                                                           |
| ---------- | ---------------------------------------------- | ------------------------------------------------------------------------------------------------------------- |
| Units      | AU, years, solar masses                        | Numbers stay near 1, so mistakes are easy to spot. G becomes 4π²                                              |
| Integrator | Semi-implicit (symplectic) Euler               | Update velocity, then position. Plain Euler spirals Earth outward; this keeps orbits stable                   |
| Timestep   | Fixed, 0.001 years (about 8.8 hours)           | Physics runs the same on any machine, whatever the frame rate                                                 |
| Time       | Accumulator ("bucket")                         | Real frame time is poured in and spent in fixed steps, so a slow frame runs more steps instead of bigger ones |
| Vectors    | `Vec3` record struct with operator overloading | `Position += Velocity * dt` reads like the physics                                                            |

### Data

A small separate tool (`Horizons/`) queries the **JPL Horizons API** for each planet's heliocentric state vector (ecliptic J2000 frame, JPL DE441 ephemeris), converts AU/day to AU/year, and saves a snapshot to `Planets.csv`. Orbit loads that file at startup, so it never needs the network to run.

Sanity check from the fetched data: Mars at 1.6373 AU moving at 4.7238 AU/year. The vis-viva equation predicts 4.724 for that distance.

### Rendering

- **Raylib-cs** for windowing and 3D
- A GLSL lighting shader: each pixel's brightness is the dot product between its surface normal and the direction to the Sun
- Physics and rendering are fully separate. The simulation knows nothing about pixels, so the renderer can be swapped without touching the physics

**The picture is not to scale, on purpose.** Distances are square-root compressed on screen so Mercury and Neptune fit in one view, and planets are drawn far larger than life. Only the drawing is squashed; the physics uses true distances.

## What's next

- **Smooth flights:** glide the camera from planet to planet instead of jumping
- **Full N-body gravity:** right now each planet feels only the Sun. Next, every body pulls on every other, and the Sun wobbles around the solar system's centre of mass
- **Accuracy check:** run the simulation forward, compare it against JPL, and report the error in km
- **The Moon,** with a smaller timestep
- **Real scale rendering:** true sizes and distances, with camera relative rendering to keep precision
- **Real Earth terrain** from NASA elevation data
- **Exoplanet systems** built from NASA's Exoplanet Archive (Kepler data)

## Controls

| Input           | Action                           |
| --------------- | -------------------------------- |
| `0`             | Focus the camera on the Sun      |
| `1` to `8`      | Focus on Mercury through Neptune |
| Left mouse drag | Look around                      |
| Mouse wheel     | Zoom                             |
| `Esc`           | Quit                             |

## Run it

**Download:** grab the latest zip from [Releases](../../releases), unzip, run `Orbit.exe` (Windows). Windows may warn that the publisher is unknown; that's normal for small unsigned projects.

**From source:** needs the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
git clone <this repo>
cd Orbit/Orbit
dotnet run
```

To refresh the planet data, run the tool in `Horizons/` and copy the new `Planets.csv` into `Orbit/`.

## Project structure

| File            | Job                                                                               |
| --------------- | --------------------------------------------------------------------------------- |
| `Program.cs`    | Opens the window and runs the loop: update, camera, draw                          |
| `Simulation.cs` | Owns the Sun and planets, loads `Planets.csv`, steps the physics, predicts orbits |
| `Body.cs`       | Mass, position, velocity; `Move` and `ApplyGravity`                               |
| `Vec3.cs`       | 3D vector with `+`, `-`, `*` and `Length`                                         |
| `Planet.cs`     | Name, body and how it looks (radius, day length)                                  |
| `Renderer.cs`   | Models, textures, shader, stars, rings, orbit lines                               |
| `FlyCamera.cs`  | Mouse and keyboard camera, planet focus                                           |
| `View.cs`       | Converts physics positions (AU) to screen positions                               |
| `shaders/`      | GLSL lighting shader                                                              |
| `textures/`     | Planet surface maps                                                               |

## Credits

- **Planet data:** [NASA JPL Horizons](https://ssd.jpl.nasa.gov/horizons/). This project is not affiliated with or endorsed by NASA or JPL.
- **Planet textures:** [Solar System Scope](https://www.solarsystemscope.com/textures/). Check their site for licence terms and attribution requirements.
- **Graphics library:** [Raylib](https://www.raylib.com/) via [Raylib-cs](https://github.com/raylib-cs/raylib-cs)

## License

The code is released under the MIT License (see `LICENSE`). The planet textures and data are not covered by it; they keep their own terms, listed under Credits.

## Author

Jashanpreet Singh
