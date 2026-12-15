# RocketSim

RocketSim is a Unity and ML-Agents simulator for configuring, training,
evaluating and inspecting control policies for reusable rocket boosters. It
supports four tasks:

- **Hover**: hold position above a fixed target;
- **Hover tracking**: reach a sequence of moving targets;
- **Leg landing**: a Falcon 9-style powered landing on legs;
- **Chopstick catch**: a kinematic catch by a tower arm.

Vehicle hardware, task conditions, rewards, learning settings, faults and
telemetry can all be configured from the in-editor panel.

This repository contains the simulator used in:

> David Muhic, Swarnendu Ghosh, Branko Ster.
> LANCER — Learning Autonomous Navigation in Complex Environment using Reinforcement Learning.

## Requirements

- Unity `6000.4.1f1`
- Unity ML-Agents package `4.0.2` (installed by Unity from `Packages/manifest.json`)
- For training: a Conda environment with the ML-Agents Python trainer. The
  published policies were trained with Python 3.10.12, `mlagents` 1.1.0 and
  PyTorch 2.1.0 (CUDA 12.1).

Set up the trainer environment once. The simulator looks for a Conda
environment named `mlagents_gpu`. To use another name, change **Conda Env
Name** on the `SimulationRunCoordinator` component in `ConfigScene`.

```bash
conda create -n mlagents_gpu python=3.10.12
conda activate mlagents_gpu
pip install torch==2.1.0 --index-url https://download.pytorch.org/whl/cu121
pip install mlagents==1.1.0
```

## Getting started

1. Open this folder as a project in Unity Hub with editor `6000.4.1f1`.
2. Open `Assets/Scenes/ConfigScene.unity` and enter Play mode.
3. Use the right-hand configuration panel to choose a vehicle and a task.
4. Run **Check Configuration** before starting training or inference.

Each launch freezes the complete panel state into a session revision under
`results/<run-id>/`. A running simulation never reads later panel edits.

There are two built-in vehicle presets, and neither can be changed:

- **Simple**: one engine, no fins and no RCS;
- **Falcon 9**: Falcon 9-like body, octaweb, grid fins and RCS.

You can save your own vehicle presets from the Vehicle tab. The policy's
observation and action sizes depend on the selected task and the enabled
hardware, so a model only works with the configuration its run recorded.

## Pretrained policies

`Assets/RocketSim/Resources/Models/` contains the trained policies
`HoverFixed`, `HoverTrackSimple3`, `L10` and `L11`. To run one, select
inference mode and enter the model's name as the run id.

## Training from the command line

Runs are normally started from the Run tab, which writes the run's own
`TrainingConfig.yaml` before every experiment. The root
[`TrainingConfig.yaml`](TrainingConfig.yaml) is a reference copy of the PPO
settings for manual `mlagents-learn` launches.

## Telemetry plots

[`tools/plot_telemetry.py`](tools/plot_telemetry.py) plots the episode and step
telemetry CSVs the simulator writes:

```bash
python tools/plot_telemetry.py path/to/telemetry_episodes.csv
```

## Documentation

- [User workflow](docs/simulator_user_workflow.md)
- [Runtime ownership and flow](docs/runtime_flow.md)
- [Simulation-session lifecycle](docs/simulation_session_lifecycle.md)
- [Reward definitions](docs/reward_functions.md)
- [Landing curriculum](docs/landing_curriculum.md)
- [Evaluation protocol](docs/evaluation_protocol.md)
- [Architecture overview](docs/rocket_sim_architecture_overview.svg)
- [Detailed architecture graph](docs/rocket_sim_architecture_visual.svg)

Runtime code is compiled in the `RocketSim.Runtime` assembly. Editor
regression tests are in `RocketSim.EditorTests` and run from Unity's Test
Runner.

## Roadmap

- [x] Public release of the code
- [ ] pip wheel and container
- [ ] API documentation and user manual with GUI screenshots

## Acknowledgements

This publication is co-funded by the European Union's Horizon Europe research
and innovation programme under the Marie Skłodowska-Curie COFUND Postdoctoral
Programme, grant agreement No. 101081355 – SMASH, and by the Republic of
Slovenia and the European Union from the European Regional Development Fund.
This work was also supported by the Slovenian Research and Innovation Agency
(ARIS), research programme P2-0241, Synergetics of complex systems and
processes.

Views and opinions expressed are however those of the author(s) only and do not
necessarily reflect those of the European Union or European Research Executive
Agency. Neither the European Union nor the granting authority can be held
responsible for them.
