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

RocketSim is part of the LANCER project (Learning Autonomous Navigation in
Complex Environment using Reinforcement Learning) at the Faculty of Computer and
Information Science, University of Ljubljana: <https://swa-g.github.io/LANCER/>.

## Citing RocketSim

If you use RocketSim, please cite (see also [CITATION.cff](CITATION.cff)):

> Swarnendu Ghosh, David Muhič, Branko Šter. RocketSim: Benchmarking
> Reinforcement-Learning Hover Control of a Reusable Booster. In *29th
> International Multiconference Information Society (IS 2026)*, Ljubljana, 2026.
> DOI: [10.70314/is.2026.skui.80](https://doi.org/10.70314/is.2026.skui.80)

```bibtex
@inproceedings{ghosh2026rocketsim,
  author    = {Ghosh, Swarnendu and Muhi{\v c}, David and {\v S}ter, Branko},
  title     = {{RocketSim}: Benchmarking Reinforcement-Learning Hover Control of a Reusable Booster},
  booktitle = {29th International Multiconference Information Society (IS 2026)},
  address   = {Ljubljana, Slovenia},
  year      = {2026},
  doi       = {10.70314/is.2026.skui.80}
}
```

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

## How training is launched

Training is started from the Run tab in Play mode. The simulator writes the
run's own `TrainingConfig.yaml`, then starts the ML-Agents trainer itself:

```bash
python -u -m mlagents.trainers.learn <run TrainingConfig.yaml> --run-id=<run-id> --force --torch-device cuda --seed <seed>
```

It uses the Python of the Conda environment above, looked up under your home
folder in `Anaconda3`, `Miniconda3`, `anaconda3` or `miniconda3`. Each launch
stores the trainer's full output in `results/<run-id>/run_logs/`. The root
[`TrainingConfig.yaml`](TrainingConfig.yaml) is a reference copy of the PPO
settings.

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
- [Modelling assumptions](docs/modelling_assumptions.md)
- [Behavior contract and regression gates](docs/behavior_contract.md)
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

## License

RocketSim is released under the [Apache License 2.0](LICENSE). See [NOTICE](NOTICE)
for the copyright and funding notice, which must be kept in copies and derived works.

Unity packages included in the project, such as `Assets/TextMesh Pro`, belong to
Unity Technologies and stay under the Unity Companion License; they are not covered
by the Apache License of this repository.
