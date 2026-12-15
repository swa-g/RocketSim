# Modelling assumptions

RocketSim models the terminal phase of a booster's flight: hovering, short
repositioning and the final descent to a pad or catch tower. Landing episodes start
at most 1 km up, descending at up to 70 m/s (leg landing) or 120 m/s (chopstick
catch). Every flight stays well below the speed of sound, and the model
is simplified accordingly. This page lists the simplifications so results can
be read in that light.

## Rigid-body dynamics

- The vehicle is a single Unity PhysX rigid body, stepped at a fixed 0.01 s.
  The policy acts every 3 physics steps (about 33 Hz).
- Gravity is constant at 9.81 m/s², on a flat, non-rotating Earth.
- Mass, centre of mass and inertia are recomputed every step from the
  remaining main and RCS propellant. Propellant slosh is not modelled.
- Landing legs touch down through PhysX colliders and contacts. The catch
  platform detects capture with a trigger volume.

## Atmosphere

- Air density falls exponentially with altitude (sea-level density 1.225
  kg/m³, scale height 8.5 km). This replaces the ISA (1976) standard
  atmosphere, which differs from it by a few percent below 1 km.
- A density multiplier (0.5–1.5×) can be set; the weather presets use 1.00–1.02.

## Body aerodynamics

- Drag uses three constant coefficients (named constants in
  `FalconAgent.Physics.cs`):
  - axial drag, 0.30, on the cross-section area;
  - crossflow drag, 1.0, on the projected side area, acting at the centre of
    pressure;
  - an extra 0.12 on the cross-section area while descending tail-first.
- There are no Mach-number or angle-of-attack tables, no aerodynamic damping
  moments and no plume–airflow interaction.

## Grid fins

Each grid fin is treated as a planar lifting surface: thin-airfoil lift
(2π·sin α) that fades out after about 23°, plus a drag rise with sin²α
(`FinAerodynamicsModel.cs`). Real grid fins have more drag and no sharp stall,
so this approximates the fins' control authority rather than their real
aerodynamics.

## Propulsion

- Thrust acts at each engine's position along its gimbal direction.
- Thrust and specific impulse scale between sea-level and vacuum values with
  ambient pressure. Propellant use follows from thrust and specific impulse.
- Throttle spools toward its command at a fixed rate. Gimbal and fin angles
  slew at fixed rates. Engines have a minimum throttle, a start-up delay, a
  shutdown transient, a minimum run time and a restart cooldown.
- RCS jets are on/off valves with a minimum pulse time and their own
  propellant.

## Wind

Wind is horizontal. Each episode has a prevailing direction and speed. Gusts
arrive as random events and the wind eases toward each new gust with a
first-order lag (`WindEnvironmentRuntime.cs`). This is a simple disturbance
model, not a spectral turbulence model such as Dryden or von Kármán, and it
has no vertical component or wind shear.

## Sensing

The policy receives the true simulator state, with no sensor noise, bias or
delay. That includes the wind vector, which a real vehicle could not measure
directly.

## Falcon 9 reference values

`Falcon9Reference.cs` holds approximate, publicly reported figures for the
Falcon 9 first stage and its Merlin 1D engines. They are not tied to one
vehicle block (dry mass and thrust differ between Full Thrust and Block 5).
The engine timing values (start-up delay, shutdown transient, minimum run time,
restart cooldown) are simulator parameters, not published data.
