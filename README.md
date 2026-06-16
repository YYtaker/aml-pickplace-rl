# Reinforcement Learning for Pick-and-Place Robotic Control in Unity

## Overview

This Unity ML-Agents project explores reinforcement learning for robotic pick-and-place control. It contains two implementations:

1. A simplified end-effector baseline using Unity ML-Agents PPO.
2. A URDF Niryo One robot arm extension using joint-level control.

The simplified baseline is the successful RL demonstration. The URDF Niryo One version was implemented and trained as an experimental extension, but it did not converge and is documented as part of the project reflection.

## Environment

- Unity version: Unity 6000.0.74f1
- Python version: Python 3.10
- ML-Agents version: 1.1.0
- PyTorch version: 2.2.1+cpu

## Implementations

### Simplified End-Effector Baseline

- Behavior name: `PickPlace`
- Training algorithm: PPO
- Training steps: 200,000
- Result: reward improved from about -0.825 to positive values, with a peak around 0.647
- Exported model: `PickPlace.onnx`
- Status: successful baseline and demonstration model

Training command:

```powershell
mlagents-learn config/pickplace_ppo.yaml --run-id=pickplace_03 --force
```

### URDF Niryo One Extension

- Behavior name: `NiryoPickPlace`
- Robot model: Niryo One imported with Unity URDF Importer
- Action space: six continuous joint actions
- Training algorithm: PPO
- Training steps: 200,000
- Result: final mean reward around -0.951
- Exported model: `NiryoPickPlace.onnx`
- Status: implemented and trained, but did not converge

Training command:

```powershell
mlagents-learn config/niryo_pickplace_ppo.yaml --run-id=niryo_01 --force
```

## Running Inference

To run either trained policy in Unity:

1. Select the agent object in the Unity scene.
2. In Behavior Parameters, set Behavior Type to `Inference Only`.
3. Drag the matching ONNX model into the Model field.
4. Enter Play Mode to run the trained policy.

Use `PickPlace.onnx` for the simplified baseline demo. The URDF model, `NiryoPickPlace.onnx`, is included as evidence of the experimental extension, but it should be presented honestly as a non-converged training result.

## Notes

The simplified end-effector task is much easier for PPO because the action space directly controls the task-relevant movement. The URDF Niryo One extension is more realistic, but joint-level control makes exploration, credit assignment, and stable grasping significantly harder.
